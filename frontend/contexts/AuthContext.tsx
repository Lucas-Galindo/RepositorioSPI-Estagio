"use client";

import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from "react";
import type { LoginResponse, Perfil } from "@/lib/api/auth";
import { refresh, logout as logoutApi } from "@/lib/api/auth";
import { extrairNomeDoToken } from "@/lib/jwt";
import { ApiError } from "@/lib/api/client";
import { definirTokens, obterTokens, registrarRenovador } from "@/lib/api/sessaoAtiva";

export interface Sessao {
  perfil: Perfil;
  nome: string;
  accessToken: string;
  refreshToken: string;
  accessTokenExpiraEm: string;
}

interface AuthContextValue {
  sessao: Sessao | null;
  /** true enquanto tenta restaurar a sessao a partir do refresh token salvo (ver "Manter conectada"). */
  carregando: boolean;
  definirSessao: (resposta: LoginResponse, manterConectada?: boolean) => void;
  encerrarSessao: () => void;
}

// Guardado somente em memoria por padrao: ao recarregar a pagina a sessao se perde. Com "Manter conectada", o refresh
// token (nunca o access token, curto e sensivel) fica no navegador para restaurar a sessao via POST /api/auth/refresh.
const CHAVE_REFRESH_TOKEN = "spi.refreshToken";
export const CHAVE_SESSAO_EXPIRADA = "spi.sessaoExpirada";

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

// O refresh token vale UMA vez. Uma renovacao por vez, inclusive entre abas do mesmo navegador (specs/087).
function comTrava<T>(tarefa: () => Promise<T>): Promise<T> {
  return typeof navigator !== "undefined" && navigator.locks
    ? (navigator.locks.request("spi-refresh", tarefa) as Promise<T>)
    : tarefa();
}

const recusado = (excecao: unknown) => excecao instanceof ApiError && excecao.status === 401;

/** Apaga o token salvo so se ainda for o que foi recusado: outra aba pode ja ter gravado um mais novo. */
function esquecerToken(token: string) {
  if (localStorage.getItem(CHAVE_REFRESH_TOKEN) === token) localStorage.removeItem(CHAVE_REFRESH_TOKEN);
}

// Em modo dev o React executa o efeito de restauracao duas vezes: as duas aguardam a mesma chamada.
let restauracaoEmAndamento: Promise<LoginResponse | null> | null = null;

function restaurarSessao(): Promise<LoginResponse | null> {
  restauracaoEmAndamento ??= comTrava(async () => {
    // Lido DENTRO da trava: outra aba pode ter acabado de trocar o token.
    const token = localStorage.getItem(CHAVE_REFRESH_TOKEN);
    if (!token) return null;
    try {
      const resposta = await refresh(token);
      localStorage.setItem(CHAVE_REFRESH_TOKEN, resposta.refreshToken);
      return resposta;
    } catch (excecao) {
      // Falha de rede nao apaga a sessao salva; so a recusa do servidor.
      if (recusado(excecao)) esquecerToken(token);
      return null;
    }
  }).finally(() => {
    restauracaoEmAndamento = null;
  });
  return restauracaoEmAndamento;
}

function guardarTokens(resposta: LoginResponse, persistir: boolean) {
  definirTokens({ perfil: resposta.perfil, accessToken: resposta.accessToken, refreshToken: resposta.refreshToken, persistir });
}

function montarSessao(resposta: LoginResponse): Sessao {
  return {
    perfil: resposta.perfil,
    nome: extrairNomeDoToken(resposta.accessToken) ?? resposta.perfil,
    accessToken: resposta.accessToken,
    refreshToken: resposta.refreshToken,
    accessTokenExpiraEm: resposta.accessTokenExpiraEm,
  };
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [sessao, setSessao] = useState<Sessao | null>(null);
  const [carregando, setCarregando] = useState(true);

  // specs/087: renovacao durante o uso. Os tokens novos ficam em sessaoAtiva; `sessao` nao muda (as telas nao recarregam).
  useEffect(() => {
    const expirar = () => {
      definirTokens(null);
      sessionStorage.setItem(CHAVE_SESSAO_EXPIRADA, "1");
      setSessao(null);
    };

    registrarRenovador((tokenRecusado) =>
      comTrava(async () => {
        const atual = obterTokens();
        if (!atual) return null;
        // Outro pedido ja renovou enquanto este esperava.
        if (atual.accessToken !== tokenRecusado) return atual.accessToken;

        const token = (atual.persistir && localStorage.getItem(CHAVE_REFRESH_TOKEN)) || atual.refreshToken;
        try {
          const resposta = await refresh(token);
          if (atual.persistir) localStorage.setItem(CHAVE_REFRESH_TOKEN, resposta.refreshToken);
          // Outra aba entrou com outra conta: nao trocar de identidade em silencio.
          if (resposta.perfil !== atual.perfil) {
            expirar();
            return null;
          }
          guardarTokens(resposta, atual.persistir);
          return resposta.accessToken;
        } catch (excecao) {
          if (!recusado(excecao)) throw excecao;
          esquecerToken(token);
          expirar();
          return null;
        }
      })
    );
    return () => registrarRenovador(null);
  }, []);

  // Restaura a sessao salva ("Manter conectada"). O estado so muda depois da chamada, nunca no corpo do efeito.
  useEffect(() => {
    restaurarSessao()
      .then((resposta) => {
        if (!resposta) return;
        guardarTokens(resposta, true);
        setSessao(montarSessao(resposta));
      })
      .finally(() => setCarregando(false));
  }, []);

  const definirSessao = useCallback((resposta: LoginResponse, manterConectada = false) => {
    guardarTokens(resposta, manterConectada);
    setSessao(montarSessao(resposta));
    if (manterConectada) {
      localStorage.setItem(CHAVE_REFRESH_TOKEN, resposta.refreshToken);
    } else {
      localStorage.removeItem(CHAVE_REFRESH_TOKEN);
    }
  }, []);

  const encerrarSessao = useCallback(() => {
    const atual = obterTokens();
    const token = atual && ((atual.persistir && localStorage.getItem(CHAVE_REFRESH_TOKEN)) || atual.refreshToken);
    definirTokens(null);
    setSessao(null);
    localStorage.removeItem(CHAVE_REFRESH_TOKEN);
    if (token) {
      logoutApi(token).catch(() => {});
    }
  }, []);

  const value = useMemo(
    () => ({ sessao, carregando, definirSessao, encerrarSessao }),
    [sessao, carregando, definirSessao, encerrarSessao]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth precisa ser usado dentro de um AuthProvider.");
  }

  return context;
}
