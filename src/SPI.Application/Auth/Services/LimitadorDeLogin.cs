using System.Globalization;
using System.Text;

namespace SPI.Application.Auth.Services
{
    // specs/084: freio de tentativas de login. Conta em memoria (reiniciar a API zera) por dois pares:
    //  - login + IP: poucas falhas bloqueiam so quem esta errando; um terceiro nao consegue trancar a conta de outra pessoa;
    //  - IP: um teto maior contra quem tenta muitos logins diferentes.
    // A tentativa e RESERVADA antes de conferir a senha, para pedidos em paralelo nao passarem juntos do limite; o sucesso
    // devolve a reserva. O bloqueio dura uma janela a partir da falha que atingiu o limite e expira sozinho.
    public class LimitadorDeLogin
    {
        private sealed class Contador
        {
            public int Tentativas;
            public DateTimeOffset ExpiraEm;
        }

        private readonly Dictionary<string, Contador> _contadores = new();
        private readonly object _trava = new();
        private readonly TimeProvider _relogio;
        private readonly int _maximoPorLogin;
        private readonly int _maximoPorIp;
        private readonly TimeSpan _janela;

        public LimitadorDeLogin(int maximoPorLogin = 5, int maximoPorIp = 30, TimeSpan? janela = null, TimeProvider? relogio = null)
        {
            _maximoPorLogin = maximoPorLogin;
            _maximoPorIp = maximoPorIp;
            _janela = janela ?? TimeSpan.FromMinutes(15);
            _relogio = relogio ?? TimeProvider.System;
        }

        // false = bloqueado; "espera" diz quanto falta. true = tentativa reservada.
        public bool TentarIniciar(string login, string? ip, out TimeSpan espera)
        {
            lock (_trava)
            {
                var agora = _relogio.GetUtcNow();
                foreach (var vencida in _contadores.Where(c => c.Value.ExpiraEm <= agora).Select(c => c.Key).ToList())
                {
                    _contadores.Remove(vencida);
                }

                var chaveLogin = ChaveLogin(login, ip);
                var chaveIp = ChaveIp(ip);
                espera = new[] { Espera(chaveLogin, _maximoPorLogin, agora), Espera(chaveIp, _maximoPorIp, agora) }.Max();
                if (espera > TimeSpan.Zero)
                {
                    return false;
                }

                Somar(chaveLogin, _maximoPorLogin, agora);
                Somar(chaveIp, _maximoPorIp, agora);
                return true;
            }
        }

        // Senha certa: zera o par login + IP e devolve a reserva do IP.
        public void RegistrarSucesso(string login, string? ip)
        {
            lock (_trava)
            {
                _contadores.Remove(ChaveLogin(login, ip));
                if (_contadores.TryGetValue(ChaveIp(ip), out var porIp) && --porIp.Tentativas <= 0)
                {
                    _contadores.Remove(ChaveIp(ip));
                }
            }
        }

        private TimeSpan Espera(string chave, int maximo, DateTimeOffset agora) =>
            _contadores.TryGetValue(chave, out var c) && c.Tentativas >= maximo ? c.ExpiraEm - agora : TimeSpan.Zero;

        private void Somar(string chave, int maximo, DateTimeOffset agora)
        {
            if (!_contadores.TryGetValue(chave, out var contador))
            {
                _contadores[chave] = contador = new Contador { ExpiraEm = agora + _janela };
            }

            // A falha que atinge o limite abre um bloqueio de uma janela inteira.
            if (++contador.Tentativas >= maximo)
            {
                contador.ExpiraEm = agora + _janela;
            }
        }

        private static string ChaveIp(string? ip) => "ip|" + (ip ?? "?");

        private static string ChaveLogin(string login, string? ip) => "login|" + Normalizar(login) + "|" + (ip ?? "?");

        // O banco compara o e-mail sem diferenciar maiusculas nem acentos (utf8mb4_unicode_ci): sem igualar aqui, cada
        // variacao do mesmo login ganharia um contador novo.
        private static string Normalizar(string login)
        {
            var texto = new StringBuilder();
            foreach (var c in login.Trim().Normalize(NormalizationForm.FormKD))
            {
                var categoria = CharUnicodeInfo.GetUnicodeCategory(c);
                if (categoria is not (UnicodeCategory.NonSpacingMark or UnicodeCategory.Format))
                {
                    texto.Append(char.ToLowerInvariant(c));
                }
            }

            return texto.ToString();
        }
    }
}
