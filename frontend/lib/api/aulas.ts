import type { SeloCobranca } from "./vinculosCobranca";
import { apiGet, apiPost, apiPut, apiDelete } from "./client";

/** Espelha SPI.Application.Aulas.Dtos.AlunoPresencaResponse. */
export interface AlunoPresenca {
  alunoId: number;
  nome: string;
  ra: string;
  /** null enquanto a aula nao foi registrada (Estoria 8). */
  presente: boolean | null;
  /** null = presente ou falta comum; "PacoteEsgotado" = presenca barrada por pacote esgotado (specs/041). */
  motivoNaoRegistro: string | null;
  /** true = aluno de fora da turma colocado nesta aula como reposicao (specs/056). */
  reposicao: boolean;
  /** specs/068: a cobranca que vale para esta aula; null quando nao calculada. */
  cobranca?: SeloCobranca | null;
}

/** Espelha SPI.Application.Aulas.Dtos.AulaResponse. Datas/horas como string ISO (DateOnly/TimeOnly do backend). */
export interface Aula {
  id: number;
  descricao: string | null;
  materiaId: number;
  materiaNome: string;
  professorId: number;
  turmaId: number | null;
  turmaNome: string | null;
  dataInicio: string;
  horaInicio: string;
  horaFim: string;
  status: "Agendada" | "Realizada" | "Cancelada";
  ativo: boolean;
  alunos: AlunoPresenca[];
  /** Avisos imediatos do registro da sessao (ex.: pacote esgotado); vazio na maioria das respostas. */
  avisos: string[];
  /** specs/064: decidido pelo servidor (hora de Sao Paulo): a chamada ja pode ser feita nos detalhes. */
  chamadaLiberada: boolean;
  /** specs/064: segundos ate o inicio quando a chamada esta bloqueada so por horario; senao null. */
  segundosParaChamada: number | null;
  /** specs/067: link da reuniao, guardado so em memoria no servidor ate o fim da aula; null se nao ha. */
  linkAula: string | null;
  /** specs/067: decidido pelo servidor: a aula ainda aceita um link (ativa, nao cancelada, nao terminou). */
  aceitaLinkAula: boolean;
}

/** Espelha SPI.Application.Aulas.Dtos.AulaRequest. */
export interface AulaRequest {
  descricao?: string | null;
  materiaId: number;
  turmaId?: number | null;
  alunoId?: number | null;
  dataInicio: string;
  horaInicio: string;
  horaFim: string;
}

export function listarAulas(
  accessToken: string,
  filtros?: {
    status?: string;
    turmaId?: number;
    alunoId?: number;
    dataInicio?: string;
    dataFim?: string;
    /** specs/074: materia e horario de inicio (HH:mm, limites inclusos); o servidor filtra. */
    materiaId?: number;
    horaInicioDe?: string;
    horaInicioAte?: string;
  }
): Promise<Aula[]> {
  return apiGet<Aula[]>("/api/aulas", accessToken, filtros);
}

export function obterAula(id: number, accessToken: string): Promise<Aula> {
  return apiGet<Aula>(`/api/aulas/${id}`, accessToken);
}

export function cadastrarAula(request: AulaRequest, accessToken: string): Promise<Aula> {
  return apiPost<Aula>("/api/aulas", request, accessToken);
}

// ---- specs/077: serie semanal de aulas (criar varias aulas de uma vez) ----

/** Espelha SPI.Application.Aulas.Dtos.HorarioSerieRequest. diaSemana: 0 = domingo ... 6 = sabado. */
export interface HorarioSerie {
  diaSemana: number | null;
  horaInicio: string | null;
  horaFim: string | null;
}

/** Espelha SPI.Application.Aulas.Dtos.RecorrenciaAulaRequest. Informe quantidadeAulas OU dataFinal (nunca os dois). */
export interface SerieAulasRequest {
  descricao?: string | null;
  materiaId: number;
  turmaId?: number | null;
  alunoId?: number | null;
  /** null = campo em branco; o servidor diz o que falta (specs/093). */
  dataInicial: string | null;
  horarios: HorarioSerie[];
  quantidadeAulas?: number | null;
  dataFinal?: string | null;
}

/** Uma data da serie calculada pelo servidor; conflito = a professora ja tem aula nesse horario. */
export interface OcorrenciaSerie {
  data: string;
  diaSemana: number;
  horaInicio: string;
  horaFim: string;
  conflito: boolean;
}

export interface PreviaSerie {
  total: number;
  limite: number;
  conflitos: number;
  podeCriar: boolean;
  aulas: OcorrenciaSerie[];
}

export interface SerieCriada {
  quantidade: number;
  aulas: Aula[];
}

export function previaSerieAulas(request: SerieAulasRequest, accessToken: string): Promise<PreviaSerie> {
  return apiPost<PreviaSerie>("/api/aulas/serie/previa", request, accessToken);
}

export function cadastrarSerieAulas(request: SerieAulasRequest, accessToken: string): Promise<SerieCriada> {
  return apiPost<SerieCriada>("/api/aulas/serie", request, accessToken);
}

export function atualizarAula(id: number, request: AulaRequest, accessToken: string): Promise<Aula> {
  return apiPut<Aula>(`/api/aulas/${id}`, request, accessToken);
}

export function excluirAula(id: number, accessToken: string): Promise<void> {
  return apiDelete(`/api/aulas/${id}`, accessToken);
}

export function registrarSessao(
  id: number,
  presencas: Record<number, boolean>,
  accessToken: string
): Promise<Aula> {
  return apiPost<Aula>(`/api/aulas/${id}/registrar-sessao`, { presencas }, accessToken);
}

export function cancelarAula(id: number, accessToken: string): Promise<Aula> {
  return apiPost<Aula>(`/api/aulas/${id}/cancelar`, {}, accessToken);
}

/** specs/067: informa ou troca o link da reuniao da aula (so em memoria no servidor). */
export function definirLinkAula(id: number, link: string, accessToken: string): Promise<Aula> {
  return apiPut<Aula>(`/api/aulas/${id}/link`, { link }, accessToken);
}

/** specs/067: remove o link da reuniao da aula. */
export function removerLinkAula(id: number, accessToken: string): Promise<Aula> {
  return apiDelete<Aula>(`/api/aulas/${id}/link`, accessToken);
}

/** specs/056: coloca um aluno de fora da turma na aula agendada (reposicao). */
export function adicionarParticipante(id: number, alunoId: number, accessToken: string): Promise<Aula> {
  return apiPost<Aula>(`/api/aulas/${id}/participantes`, { alunoId }, accessToken);
}

/** specs/056: retira um aluno de reposicao da aula agendada. */
export function removerParticipante(id: number, alunoId: number, accessToken: string): Promise<void> {
  return apiDelete(`/api/aulas/${id}/participantes/${alunoId}`, accessToken);
}
