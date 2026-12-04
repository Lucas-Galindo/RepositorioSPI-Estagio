"use client";

import { useEffect, useRef, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Icon } from "@/components/shared/Icon";
import { InfoTooltip } from "@/components/shared/InfoTooltip";
import { EmptyState } from "@/components/shared/EmptyState";
import { DateInput } from "@/components/shared/DateInput";
import { useAuth } from "@/contexts/AuthContext";
import { usePageHeader } from "@/lib/usePageHeader";
import { obterRelatorioFinanceiro, obterIndicadoresFinanceiros, type RelatorioFinanceiro, type IndicadoresFinanceirosFiltrados } from "@/lib/api/relatorios";
import { listarFormasPagamento, type FormaPagamento } from "@/lib/api/pagamentos";
import { listarAlunos, type Aluno } from "@/lib/api/alunos";
import { listarTurmas, type Turma } from "@/lib/api/turmas";
import { listarMaterias, type Materia } from "@/lib/api/materias";
import { currency, fmtMesAbreviado, fmtData } from "@/lib/format";
import { ApiError } from "@/lib/api/client";

// Relatorio Financeiro Consolidado (Sprint 8): complementa a Visao Geral
// (Financeiro > Visao Geral, sempre mes corrente) permitindo filtrar
// qualquer periodo/forma/aluno/turma -- sem duplicar aquela tela.
//
// O filtro de semestre e so um atalho de UI: preenche inicio/fim do ano
// corrente (Jan-Jun ou Jul-Dez) e some -- os campos de data continuam
// editaveis manualmente depois.
function periodoSemestre(semestre: "1" | "2"): { inicio: string; fim: string } {
  const ano = new Date().getFullYear();
  return semestre === "1" ? { inicio: `${ano}-01-01`, fim: `${ano}-06-30` } : { inicio: `${ano}-07-01`, fim: `${ano}-12-31` };
}

// specs/048: persiste os filtros da pagina (ida e volta do detalhe de
// Entradas/Saidas, specs/045) so dentro da sessao da aba -- por isso
// sessionStorage, nunca localStorage (que sobreviveria a fechar o navegador).
const CHAVE_FILTROS = "spi:filtros-relatorio-financeiro";

type FiltrosSalvos = {
  aba?: "financeiro" | "indicadores";
  inicio?: string;
  fim?: string;
  formaPagamentoId?: string;
  alunoId?: string;
  turmaId?: string;
  materiaId?: string;
  semestre?: string;
  tipoLancamento?: "todos" | "Entrada" | "Saida";
};

export default function RelatorioFinanceiroPage() {
  usePageHeader("Relatórios", "Relatório Financeiro Consolidado");
  const { sessao } = useAuth();
  const router = useRouter();

  // Duas visoes dentro da mesma pagina (Sprint 3 da evolucao do Financeiro):
  // troca de estado local, sem navegacao de rota.
  const [aba, setAba] = useState<"financeiro" | "indicadores">("financeiro");

  const [dados, setDados] = useState<RelatorioFinanceiro | null>(null);
  const [indicadoresDados, setIndicadoresDados] = useState<IndicadoresFinanceirosFiltrados | null>(null);
  const [formas, setFormas] = useState<FormaPagamento[]>([]);
  const [alunos, setAlunos] = useState<Aluno[]>([]);
  const [turmas, setTurmas] = useState<Turma[]>([]);
  const [materias, setMaterias] = useState<Materia[]>([]);
  const [erro, setErro] = useState("");
  const [erroIndicadores, setErroIndicadores] = useState("");

  const [inicio, setInicio] = useState("");
  const [fim, setFim] = useState("");
  const [formaPagamentoId, setFormaPagamentoId] = useState("");
  const [alunoId, setAlunoId] = useState("");
  const [turmaId, setTurmaId] = useState("");
  const [materiaId, setMateriaId] = useState("");
  const [semestre, setSemestre] = useState("");

  // Filtro de tipo da tabela de lançamentos (specs/022) — estado de UI puro,
  // independente do estado de dados (indicadoresDados): trocar de período não
  // deve resetar esse filtro (FR-009).
  const [tipoLancamento, setTipoLancamento] = useState<"todos" | "Entrada" | "Saida">("todos");

  // Le os filtros salvos so apos o mount, de proposito: sessionStorage nao
  // existe no SSR, e usar isso num inicializador preguicoso do useState
  // quebraria a hidratacao (server sem filtro salvo x client com filtro
  // salvo) -- mesmo cuidado ja aplicado em ThemeContext.tsx para localStorage.
  useEffect(() => {
    try {
      const salvo = sessionStorage.getItem(CHAVE_FILTROS);
      if (!salvo) return;
      const filtros: FiltrosSalvos = JSON.parse(salvo);
      // eslint-disable-next-line react-hooks/set-state-in-effect
      if (filtros.aba !== undefined) setAba(filtros.aba);
      if (filtros.inicio !== undefined) setInicio(filtros.inicio);
      if (filtros.fim !== undefined) setFim(filtros.fim);
      if (filtros.formaPagamentoId !== undefined) setFormaPagamentoId(filtros.formaPagamentoId);
      if (filtros.alunoId !== undefined) setAlunoId(filtros.alunoId);
      if (filtros.turmaId !== undefined) setTurmaId(filtros.turmaId);
      if (filtros.materiaId !== undefined) setMateriaId(filtros.materiaId);
      if (filtros.semestre !== undefined) setSemestre(filtros.semestre);
      if (filtros.tipoLancamento !== undefined) setTipoLancamento(filtros.tipoLancamento);
    } catch {
      // ambiente sem sessionStorage (navegacao privada restrita): mantem o padrao
    }
  }, []);

  // Grava a cada mudanca, para a proxima leitura (ida ao detalhe e volta,
  // specs/045) encontrar o estado mais recente.
  useEffect(() => {
    try {
      const filtros: FiltrosSalvos = { aba, inicio, fim, formaPagamentoId, alunoId, turmaId, materiaId, semestre, tipoLancamento };
      sessionStorage.setItem(CHAVE_FILTROS, JSON.stringify(filtros));
    } catch {
      // ignora falha de persistencia (ex: sessionStorage indisponivel)
    }
  }, [aba, inicio, fim, formaPagamentoId, alunoId, turmaId, materiaId, semestre, tipoLancamento]);

  useEffect(() => {
    if (!sessao) return;
    listarFormasPagamento(sessao.accessToken).then(setFormas).catch(() => setFormas([]));
    listarAlunos(sessao.accessToken, { ativo: true }).then(setAlunos).catch(() => setAlunos([]));
    listarTurmas(sessao.accessToken, { ativo: true }).then(setTurmas).catch(() => setTurmas([]));
    listarMaterias(sessao.accessToken, { ativo: true }).then(setMaterias).catch(() => setMaterias([]));
  }, [sessao]);

  // Contador de requisicoes: evita que uma resposta antiga (de um filtro ja
  // substituido) chegue depois da mais recente e sobrescreva a tela com dados
  // errados -- pode acontecer quando dois filtros mudam em sequencia rapida
  // (ex: preencher inicio e fim do periodo em seguida).
  const requisicaoAtual = useRef(0);
  useEffect(() => {
    if (!sessao) return;
    const idDestaRequisicao = ++requisicaoAtual.current;
    obterRelatorioFinanceiro(sessao.accessToken, {
      inicio: inicio || undefined,
      fim: fim || undefined,
      formaPagamentoId: formaPagamentoId ? Number(formaPagamentoId) : undefined,
      alunoId: alunoId ? Number(alunoId) : undefined,
      turmaId: turmaId ? Number(turmaId) : undefined,
      materiaId: materiaId ? Number(materiaId) : undefined,
    })
      .then((resultado) => {
        if (idDestaRequisicao === requisicaoAtual.current) {
          setErro("");
          setDados(resultado);
        }
      })
      .catch((excecao) => {
        if (idDestaRequisicao === requisicaoAtual.current) {
          setErro(excecao instanceof ApiError ? excecao.message : "Não foi possível carregar o relatório.");
        }
      });
  }, [sessao, inicio, fim, formaPagamentoId, alunoId, turmaId, materiaId]);

  // Indicadores buscados em paralelo, independente da aba ativa, pra troca
  // de aba ser instantanea (sem esperar a requisicao). Nao usa formaPagamentoId
  // (esse filtro so existe na Visao Financeiro).
  const requisicaoIndicadoresAtual = useRef(0);
  useEffect(() => {
    if (!sessao) return;
    const idDestaRequisicao = ++requisicaoIndicadoresAtual.current;
    obterIndicadoresFinanceiros(sessao.accessToken, {
      inicio: inicio || undefined,
      fim: fim || undefined,
      turmaId: turmaId ? Number(turmaId) : undefined,
      materiaId: materiaId ? Number(materiaId) : undefined,
      alunoId: alunoId ? Number(alunoId) : undefined,
    })
      .then((resultado) => {
        if (idDestaRequisicao === requisicaoIndicadoresAtual.current) {
          setErroIndicadores("");
          setIndicadoresDados(resultado);
        }
      })
      .catch((excecao) => {
        if (idDestaRequisicao === requisicaoIndicadoresAtual.current) {
          setErroIndicadores(excecao instanceof ApiError ? excecao.message : "Não foi possível carregar os indicadores.");
        }
      });
  }, [sessao, inicio, fim, turmaId, materiaId, alunoId]);

  const selecionarSemestre = (valor: string) => {
    setSemestre(valor);
    if (valor === "1" || valor === "2") {
      const periodo = periodoSemestre(valor);
      setInicio(periodo.inicio);
      setFim(periodo.fim);
    }
  };

  const limparFiltros = () => {
    setInicio("");
    setFim("");
    setFormaPagamentoId("");
    setAlunoId("");
    setTurmaId("");
    setMateriaId("");
    setSemestre("");
    setTipoLancamento("todos");
  };
  const temFiltro = Boolean(inicio || fim || formaPagamentoId || alunoId || turmaId || materiaId || tipoLancamento !== "todos");

  // Math.max(1, ...) em vez de só Math.max(...): se não houver nenhum valor
  // (array vazio) ou o maior total for 0, usamos 1 como "maior" só para não
  // dividir por zero nas barras abaixo (`largura = total / maior * 100`).
  const maiorForma = Math.max(1, ...(dados?.porFormaPagamento.map((f) => f.total) ?? [1]));
  const maiorTurma = Math.max(1, ...(dados?.porTurma.map((t) => t.total) ?? [1]));
  const totalPorTurma = dados?.porTurma.reduce((s, t) => s + t.total, 0) ?? 0;

  // Lista de lançamentos da Visão de Indicadores já filtrada pelo botão
  // Entradas/Saídas (tipoLancamento) — calculada aqui fora do JSX pra não
  // precisar de uma função anônima auto-executada ((() => {...})()) dentro
  // do return só pra fazer essa conta (mesma ideia de maiorForma/maiorTurma
  // acima: computar antes, só desenhar a tela depois).
  const lancamentosFiltrados = indicadoresDados
    ? tipoLancamento === "todos"
      ? indicadoresDados.lancamentos
      : indicadoresDados.lancamentos.filter((l) => l.tipo === tipoLancamento)
    : [];

  return (
    <>
      <Link href="/relatorios" className="breadcrumb">
        <Icon name="back" size={13} /> Relatórios
      </Link>

      <div className="financeiro-tabs" style={{ marginBottom: 18 }}>
        <button type="button" className={`btn btn-sm ${aba === "financeiro" ? "btn-primary" : "btn-ghost"}`} onClick={() => setAba("financeiro")}>
          Visão Financeiro
        </button>
        <button type="button" className={`btn btn-sm ${aba === "indicadores" ? "btn-primary" : "btn-ghost"}`} onClick={() => setAba("indicadores")}>
          Visão de Indicadores
        </button>
      </div>

      <div className="filter-bar">
        <DateInput className="filter-input filter-date" value={inicio} onChange={setInicio} title="Recebido/pago a partir de" />
        <DateInput className="filter-input filter-date" value={fim} onChange={setFim} title="Recebido/pago até" />
        <select className="filter-select" value={semestre} onChange={(e) => selecionarSemestre(e.target.value)}>
          <option value="">Semestre — todos</option>
          <option value="1">1º semestre</option>
          <option value="2">2º semestre</option>
        </select>
        {aba === "financeiro" && (
          <select className="filter-select" value={formaPagamentoId} onChange={(e) => setFormaPagamentoId(e.target.value)}>
            <option value="">Forma — todas</option>
            {formas.map((f) => (
              <option key={f.id} value={f.id}>
                {f.forma}
              </option>
            ))}
          </select>
        )}
        <select className="filter-select" value={turmaId} onChange={(e) => setTurmaId(e.target.value)}>
          <option value="">Turma — todas</option>
          {turmas.map((t) => (
            <option key={t.id} value={t.id}>
              {t.nome}
            </option>
          ))}
        </select>
        <select className="filter-select" value={materiaId} onChange={(e) => setMateriaId(e.target.value)}>
          <option value="">Matéria — todas</option>
          {materias.map((m) => (
            <option key={m.id} value={m.id}>
              {m.nome}
            </option>
          ))}
        </select>
        <select className="filter-select" value={alunoId} onChange={(e) => setAlunoId(e.target.value)}>
          <option value="">Aluno — todos</option>
          {alunos.map((a) => (
            <option key={a.id} value={a.id}>
              {a.nome}
            </option>
          ))}
        </select>
        {temFiltro && (
          <button type="button" className="filter-clear" onClick={limparFiltros}>
            Limpar filtros
          </button>
        )}
      </div>

      {aba === "financeiro" && erro && <EmptyState title="Não foi possível carregar" desc={erro} />}
      {aba === "financeiro" && !erro && !dados && <p className="count-text">Carregando...</p>}

      {/* specs/096: com erro, os totais da consulta anterior saem da tela (vale tambem para os indicadores). */}
      {aba === "financeiro" && !erro && dados && (
        <>
          <div className="kpi-row kpi-row-3">
            <div className="kpi">
              <div className="label">
                <Icon name="wallet" size={12} /> Recebido
                <InfoTooltip text="Total efetivamente recebido dos alunos dentro do período filtrado." />
              </div>
              <div className="value turq">{currency(dados.totalRecebido)}</div>
            </div>
            <div className="kpi">
              <div className="label">
                <Icon name="money" size={12} /> Pago
                <InfoTooltip text="Total efetivamente pago em despesas dentro do período filtrado." />
              </div>
              <div className="value">{currency(dados.totalPago)}</div>
            </div>
            <div className="kpi">
              <div className="label">
                <Icon name="cal" size={12} /> Saldo realizado
                <InfoTooltip text="Diferença entre o que já entrou e o que já saiu no período — o saldo que de fato aconteceu." />
              </div>
              <div className={`value ${dados.saldoRealizado >= 0 ? "turq" : "danger"}`}>{currency(dados.saldoRealizado)}</div>
            </div>
          </div>

          <div className="kpi-row kpi-row-3">
            <div className="kpi">
              <div className="label">
                <Icon name="warn" size={12} /> Receita pendente
                <InfoTooltip text="Total que ainda falta receber dos alunos, incluindo o que já está atrasado." />
              </div>
              <div className="value gold">{currency(dados.receitaPendente)}</div>
            </div>
            <div className="kpi">
              <div className="label">
                <Icon name="warn" size={12} /> Despesa pendente
                <InfoTooltip text="Total que ainda falta pagar em despesas, incluindo o que já está atrasado." />
              </div>
              <div className="value gold">{currency(dados.despesaPendente)}</div>
            </div>
            <div className="kpi">
              <div className="label">
                <Icon name="fwd" size={12} /> Saldo previsto
                <InfoTooltip text="O saldo que você teria se tudo que está em aberto (a receber e a pagar) fosse recebido e pago." />
              </div>
              <div className={`value ${dados.saldoPrevisto >= 0 ? "turq" : "danger"}`}>{currency(dados.saldoPrevisto)}</div>
            </div>
          </div>

          <div className="grid-2b">
            <div className="mini-panel">
              <h4>
                <Icon name="users" size={15} /> Somatória por turma
              </h4>
              <p className="hint" style={{ marginTop: -4, marginBottom: 10 }}>
                Total recebido, pela turma das aulas cobradas
              </p>
              {dados.porTurma.length ? (
                <div className="bar-list">
                  {dados.porTurma.map((t) => (
                    <div className="bar-row" key={t.chave}>
                      <div className="lb">{t.chave}</div>
                      <div className="bar-track">
                        <div className="bar-fill" style={{ width: `${(t.total / maiorTurma) * 100}%` }} />
                      </div>
                      <div className="val">{currency(t.total)}</div>
                    </div>
                  ))}
                </div>
              ) : (
                <EmptyState title="Sem dados" desc="Nenhum recebimento no período/filtros selecionados." />
              )}
            </div>

            <div className="mini-panel">
              <h4>
                <Icon name="wallet" size={15} /> Recebido por forma de pagamento
              </h4>
              {dados.porFormaPagamento.length ? (
                <div className="bar-list">
                  {dados.porFormaPagamento.map((f) => (
                    <div className="bar-row" key={f.chave}>
                      <div className="lb">{f.chave}</div>
                      <div className="bar-track">
                        <div className="bar-fill" style={{ width: `${(f.total / maiorForma) * 100}%` }} />
                      </div>
                      <div className="val">{currency(f.total)}</div>
                    </div>
                  ))}
                </div>
              ) : (
                <EmptyState title="Sem dados" desc="Nenhum recebimento no período/filtros selecionados." />
              )}
            </div>
          </div>

          <div className="grid-2b" style={{ marginTop: 24 }}>
            <div className="mini-panel">
              <h4>
                <Icon name="users" size={15} /> Recebido por aluno
              </h4>
              {dados.porAluno.length ? (
                dados.porAluno.map((a) => (
                  <div className="lesson-item" key={a.chave} style={{ cursor: "default" }}>
                    <div className="lesson-info">
                      <div className="subj">{a.chave}</div>
                    </div>
                    <div style={{ fontWeight: 700, fontSize: 12.5 }}>{currency(a.total)}</div>
                  </div>
                ))
              ) : (
                <EmptyState title="Sem dados" desc="Nenhum recebimento no período/filtros selecionados." />
              )}
            </div>

            <div className="mini-panel">
              <h4>
                <Icon name="book" size={15} /> Distribuição turma x particular
              </h4>
              <p className="hint" style={{ marginTop: -4, marginBottom: 10 }}>
                Participação de cada modalidade no total recebido
              </p>
              {dados.porTurma.length ? (
                <div className="bar-list">
                  {dados.porTurma.map((t) => (
                    <div className="bar-row" key={t.chave}>
                      <div className="lb">{t.chave}</div>
                      <div className="bar-track">
                        <div className="bar-fill" style={{ width: `${totalPorTurma ? (t.total / totalPorTurma) * 100 : 0}%` }} />
                      </div>
                      <div className="val">{totalPorTurma ? Math.round((t.total / totalPorTurma) * 100) : 0}%</div>
                    </div>
                  ))}
                </div>
              ) : (
                <EmptyState title="Sem dados" desc="Nenhum recebimento no período/filtros selecionados." />
              )}
            </div>
          </div>
        </>
      )}

      {aba === "indicadores" && erroIndicadores && <EmptyState title="Não foi possível carregar" desc={erroIndicadores} />}
      {aba === "indicadores" && !erroIndicadores && !indicadoresDados && <p className="count-text">Carregando...</p>}

      {aba === "indicadores" && !erroIndicadores && indicadoresDados && (
        <>
          <div className="kpi-row kpi-row-2">
            <div className="kpi">
              <div className="label">
                <Icon name="warn" size={12} /> Inadimplência
                <InfoTooltip text="Percentual do valor total vencido no período que ainda não foi recebido." />
              </div>
              <div className={`value ${indicadoresDados.indicadores.taxaInadimplenciaPercentual > 0 ? "danger" : "turq"}`}>
                {indicadoresDados.indicadores.taxaInadimplenciaPercentual}%
              </div>
              <div className="delta">Do valor vencido no período</div>
            </div>
            <div className="kpi">
              <div className="label">
                <Icon name="cal" size={12} /> Prazo médio de atraso
                <InfoTooltip text="Quantos dias, em média, os pagamentos atrasados demoram para ser recebidos após o vencimento." />
              </div>
              <div className="value">
                {indicadoresDados.indicadores.prazoMedioAtrasoDias !== null ? `${indicadoresDados.indicadores.prazoMedioAtrasoDias} dias` : "—"}
              </div>
              <div className="delta">Contas pagas com atraso</div>
            </div>
          </div>

          <p className="hint" style={{ marginTop: -10, marginBottom: 18 }}>
            Filtros de turma/matéria/aluno aqui se aplicam só ao lado da receita — despesas (Contas a Pagar) não têm ligação
            com aluno/turma/matéria, então continuam representando o total do negócio.
          </p>

          <div className="grid-2b">
            <div className="mini-panel">
              <h4>
                <Icon name="money" size={15} /> Lançamentos do período
              </h4>
              <div style={{ display: "flex", gap: 8, marginBottom: 12 }}>
                {/* Cada botão alterna o filtro: clicar de novo no que já está
                    ativo volta para "todos" (por isso o valor novo depende do
                    valor atual, "tipo => tipo === X ? todos : X", em vez de
                    simplesmente fixar o botão clicado). */}
                <button
                  type="button"
                  className={`btn btn-sm ${tipoLancamento === "Entrada" ? "btn-primary" : "btn-ghost"}`}
                  onClick={() => setTipoLancamento((tipo) => (tipo === "Entrada" ? "todos" : "Entrada"))}
                >
                  Entradas
                </button>
                <button
                  type="button"
                  className={`btn btn-sm ${tipoLancamento === "Saida" ? "btn-primary" : "btn-ghost"}`}
                  onClick={() => setTipoLancamento((tipo) => (tipo === "Saida" ? "todos" : "Saida"))}
                >
                  Saídas
                </button>
              </div>
              {lancamentosFiltrados.length === 0 ? (
                <EmptyState
                  title="Sem lançamentos"
                  desc={
                    tipoLancamento === "Entrada"
                      ? "Nenhuma entrada no período."
                      : tipoLancamento === "Saida"
                        ? "Nenhuma saída no período."
                        : "Nenhum lançamento no período."
                  }
                />
              ) : (
                <div className="table-wrap" style={{ boxShadow: "none", margin: 0 }}>
                  <table>
                    <thead>
                      <tr>
                        <th>Descrição</th>
                        <th>Data</th>
                      </tr>
                    </thead>
                    <tbody>
                      {lancamentosFiltrados.map((lancamento) => (
                        <tr
                          key={`${lancamento.tipo}-${lancamento.id}`}
                          className="row-link"
                          onClick={() =>
                            router.push(
                              lancamento.tipo === "Entrada"
                                ? `/financeiro/contas-a-receber/${lancamento.id}`
                                : `/financeiro/contas-a-pagar/${lancamento.id}`
                            )
                          }
                        >
                          <td>{lancamento.descricao}</td>
                          <td>{fmtData(lancamento.dataVencimento)}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </div>

            <div className="mini-panel">
              <h4>
                <Icon name="wallet" size={15} /> Fluxo de caixa (últimos 6 meses)
                <InfoTooltip text="Quanto entrou, quanto saiu e qual foi o saldo do seu caixa em cada um dos últimos 6 meses." />
              </h4>
              <div className="table-wrap" style={{ boxShadow: "none", margin: 0 }}>
                <table>
                  <thead>
                    <tr>
                      <th>Período</th>
                      <th>Entradas</th>
                      <th>Saídas</th>
                      <th>Saldo</th>
                    </tr>
                  </thead>
                  <tbody>
                    {indicadoresDados.fluxoCaixaMensal.map((item) => (
                      <tr key={`${item.ano}-${item.mes}`}>
                        <td>{fmtMesAbreviado(item.ano, item.mes)}</td>
                        <td>{currency(item.entradas)}</td>
                        <td>{currency(item.saidas)}</td>
                        <td style={{ color: item.saldo >= 0 ? "var(--c-accent-deep)" : "var(--c-danger)", fontWeight: 700 }}>
                          {currency(item.saldo)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            </div>
          </div>
        </>
      )}
    </>
  );
}
