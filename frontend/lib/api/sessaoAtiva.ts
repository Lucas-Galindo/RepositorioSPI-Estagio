/**
 * Tokens vigentes da sessao, fora do estado do React (specs/087). Renovar o token NAO pode mudar o objeto `sessao`:
 * varias telas buscam dados quando ele muda e apagariam o que esta sendo digitado.
 */
export interface TokensAtivos {
  perfil: string;
  accessToken: string;
  refreshToken: string;
  /** "Manter conectada": o refresh token vigente tambem fica no armazenamento do navegador. */
  persistir: boolean;
}

type Renovador = (tokenRecusado: string) => Promise<string | null>;

let tokens: TokensAtivos | null = null;
let renovador: Renovador | null = null;

export const obterTokens = () => tokens;

export function definirTokens(novos: TokensAtivos | null) {
  tokens = novos;
}

export function registrarRenovador(funcao: Renovador | null) {
  renovador = funcao;
}

/** Devolve um access token valido no lugar do recusado, ou null quando a sessao nao pode mais ser renovada. */
export function renovarAcesso(tokenRecusado: string): Promise<string | null> {
  return renovador ? renovador(tokenRecusado) : Promise.resolve(null);
}
