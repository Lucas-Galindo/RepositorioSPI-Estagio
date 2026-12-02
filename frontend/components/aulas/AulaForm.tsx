"use client";

import { useEffect, useRef, useState, type FormEvent } from "react";
import { useRouter, useSearchParams } from "next/navigation";
import { Icon } from "@/components/shared/Icon";
import { DateInput } from "@/components/shared/DateInput";
import { TimeInput } from "@/components/shared/TimeInput";
import { useAuth } from "@/contexts/AuthContext";
import { useToast } from "@/contexts/ToastContext";
import { ApiError } from "@/lib/api/client";
import { listarMaterias, type Materia } from "@/lib/api/materias";
import { listarTurmas, type Turma } from "@/lib/api/turmas";
import { listarAlunos, type Aluno } from "@/lib/api/alunos";
import {
  cadastrarAula,
  atualizarAula,
  cadastrarSerieAulas,
  previaSerieAulas,
  type Aula,
  type AulaRequest,
  type PreviaSerie,
  type SerieAulasRequest,
} from "@/lib/api/aulas";
import { RecorrenciaAulas, type DadosRecorrencia } from "@/components/aulas/RecorrenciaAulas";

const RECORRENCIA_VAZIA: DadosRecorrencia = {
  dataInicial: "",
  linhas: [{ chave: 1, diaSemana: "", horaInicio: "", horaFim: "" }],
  termino: "quantidade",
  quantidade: "",
  dataFinal: "",
};

interface AulaFormProps {
  aula?: Aula;
  /** Pre-preenche a data ao criar (ex: vinda de um clique na Agenda). Tem prioridade sobre "?data=" na URL. */
  dataPadrao?: string;
  /** Quando informado, substitui a navegacao padrao apos salvar (uso no popup da Agenda). */
  onSalvo?: (aula: Aula) => void;
  /** Quando informado, substitui a navegacao padrao ao cancelar (uso no popup da Agenda). */
  onCancelar?: () => void;
}

export function AulaForm({ aula, dataPadrao, onSalvo, onCancelar }: AulaFormProps) {
  const { sessao } = useAuth();
  const { mostrarToast } = useToast();
  const router = useRouter();
  const searchParams = useSearchParams();
  const editando = Boolean(aula);
  // Vinda da Agenda (clique num dia do calendario): pre-preenche a data,
  // so ao criar -- editando sempre usa a data ja salva na aula.
  const dataPreSelecionada = dataPadrao ?? searchParams.get("data");

  const [materias, setMaterias] = useState<Materia[]>([]);
  const [turmas, setTurmas] = useState<Turma[]>([]);
  const [alunos, setAlunos] = useState<Aluno[]>([]);

  const [descricao, setDescricao] = useState(aula?.descricao ?? "");
  const [materiaId, setMateriaId] = useState(aula?.materiaId.toString() ?? "");
  const [turmaId, setTurmaId] = useState(aula?.turmaId?.toString() ?? "");
  const [alunoId, setAlunoId] = useState(aula?.alunos[0]?.alunoId.toString() ?? "");
  const [dataInicio, setDataInicio] = useState(aula?.dataInicio ?? dataPreSelecionada ?? "");
  const [horaInicio, setHoraInicio] = useState(aula?.horaInicio.slice(0, 5) ?? "");
  const [horaFim, setHoraFim] = useState(aula?.horaFim.slice(0, 5) ?? "");
  const [erros, setErros] = useState<string[]>([]);
  const [salvando, setSalvando] = useState(false);

  // specs/077: "Repetir esta aula" so existe ao criar; a edicao continua de uma aula so.
  const [repetir, setRepetir] = useState(false);
  const [recorrencia, setRecorrencia] = useState<DadosRecorrencia>(RECORRENCIA_VAZIA);
  const [previa, setPrevia] = useState<PreviaSerie | null>(null);
  const [carregandoPrevia, setCarregandoPrevia] = useState(false);
  const [erroPrevia, setErroPrevia] = useState<string | null>(null);
  // Numero do ultimo pedido de previa: uma resposta atrasada de um pedido antigo nao pode reaparecer depois de a serie mudar.
  const pedidoPrevia = useRef(0);

  // De uma aula ja realizada so a descricao pode mudar (o backend recusa o resto);
  // os demais campos ficam travados pra nao oferecer uma edicao que vai falhar.
  const somenteDescricao = editando && aula?.status === "Realizada";

  useEffect(() => {
    if (!sessao) return;
    listarMaterias(sessao.accessToken, { ativo: true }).then(setMaterias).catch(() => setMaterias([]));
    listarTurmas(sessao.accessToken, { ativo: true }).then(setTurmas).catch(() => setTurmas([]));
    listarAlunos(sessao.accessToken, { ativo: true }).then(setAlunos).catch(() => setAlunos([]));
  }, [sessao]);

  // O que a aula unica e a serie dividem; o servidor valida tudo (inclusive turma OU aluno).
  const camposDaAula = () => ({
    descricao: descricao || null,
    materiaId: Number(materiaId),
    turmaId: turmaId ? Number(turmaId) : null,
    alunoId: turmaId || !alunoId ? null : Number(alunoId),
  });

  // Monta o pedido da serie com o que foi digitado; o servidor calcula as datas.
  // specs/093: campo em branco vai como null, sem inventar valor (dia vazio virava domingo).
  const montarSerie = (): SerieAulasRequest => ({
    ...camposDaAula(),
    dataInicial: recorrencia.dataInicial || null,
    horarios: recorrencia.linhas.map((l) => ({
      diaSemana: l.diaSemana === "" ? null : Number(l.diaSemana),
      horaInicio: l.horaInicio ? `${l.horaInicio}:00` : null,
      horaFim: l.horaFim ? `${l.horaFim}:00` : null,
    })),
    quantidadeAulas: recorrencia.termino === "quantidade" && recorrencia.quantidade ? Number(recorrencia.quantidade) : null,
    dataFinal: recorrencia.termino === "dataFinal" ? recorrencia.dataFinal || null : null,
  });

  // Qualquer mudanca na serie invalida a previa mostrada (e ignora a resposta de um pedido ainda em andamento).
  const limparPrevia = () => {
    pedidoPrevia.current += 1;
    setPrevia(null);
    setErroPrevia(null);
    setCarregandoPrevia(false);
  };

  const mudarRecorrencia = (dados: DadosRecorrencia) => {
    setRecorrencia(dados);
    limparPrevia();
  };

  const alternarRepetir = (marcado: boolean) => {
    setRepetir(marcado);
    setErros([]);
    limparPrevia();
    // Leva a data ja escolhida (ex.: clique na Agenda) para o inicio da serie.
    if (marcado && !recorrencia.dataInicial && dataInicio) setRecorrencia({ ...recorrencia, dataInicial: dataInicio });
  };

  const verPrevia = async () => {
    if (!sessao) return;
    limparPrevia();
    const pedido = pedidoPrevia.current;
    setCarregandoPrevia(true);
    try {
      const resposta = await previaSerieAulas(montarSerie(), sessao.accessToken);
      if (pedido === pedidoPrevia.current) setPrevia(resposta);
    } catch (excecao) {
      if (pedido === pedidoPrevia.current) {
        setErroPrevia(excecao instanceof ApiError ? (excecao.details ?? [excecao.message]).join(" ") : "Não foi possível calcular a prévia.");
      }
    } finally {
      if (pedido === pedidoPrevia.current) setCarregandoPrevia(false);
    }
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (!sessao) return;

    setErros([]);
    setSalvando(true);

    try {
      let salva: Aula;
      let mensagem: string;
      let destino: string;

      if (repetir) {
        const serie = await cadastrarSerieAulas(montarSerie(), sessao.accessToken);
        salva = serie.aulas[0];
        mensagem = `${serie.quantidade} ${serie.quantidade === 1 ? "aula agendada" : "aulas agendadas"} com sucesso.`;
        destino = "/aulas";
      } else {
        const request: AulaRequest = {
          ...camposDaAula(),
          dataInicio,
          horaInicio: `${horaInicio}:00`,
          horaFim: `${horaFim}:00`,
        };
        salva = editando && aula
          ? await atualizarAula(aula.id, request, sessao.accessToken)
          : await cadastrarAula(request, sessao.accessToken);
        // specs/064: o formulario so agenda; a chamada se faz nos detalhes da aula, depois do inicio.
        mensagem = editando ? "Aula atualizada com sucesso." : "Aula agendada com sucesso.";
        destino = `/aulas/${salva.id}`;
      }

      mostrarToast(mensagem);
      if (onSalvo) {
        onSalvo(salva);
      } else {
        router.push(destino);
      }
    } catch (excecao) {
      setErros(excecao instanceof ApiError ? excecao.details ?? [excecao.message] : [repetir ? "Não foi possível agendar as aulas." : "Não foi possível salvar a aula."]);
    } finally {
      setSalvando(false);
    }
  };

  return (
    <div className="form-wrap">
      <form onSubmit={handleSubmit}>
        {erros.length > 0 && (
          <div className="err-banner show" style={{ marginBottom: 20 }}>
            <Icon name="warn" size={15} />
            <span>{erros[0]}</span>
          </div>
        )}

        {somenteDescricao && (
          <p className="hint" style={{ marginBottom: 16 }}>
            Esta aula já foi realizada: só a descrição pode ser alterada.
          </p>
        )}

        <div className="form-section">
          <div className="fs-title">
            <span className="fs-num">1</span> O que e quando
          </div>
          <div className="field-grid">
            <div className="field">
              <label>
                Matéria<span className="req">*</span>
              </label>
              <select required disabled={somenteDescricao} value={materiaId} onChange={(e) => setMateriaId(e.target.value)}>
                <option value="">Selecione...</option>
                {materias.map((m) => (
                  <option key={m.id} value={m.id}>
                    {m.nome}
                  </option>
                ))}
              </select>
            </div>
            <div className="field">
              <label>Turma (opcional)</label>
              <select
                value={turmaId}
                disabled={somenteDescricao}
                onChange={(e) => {
                  setTurmaId(e.target.value);
                  if (e.target.value) setAlunoId("");
                  // specs/075: so na criacao, so se a materia da aula ainda nao foi escolhida e a da turma esta entre as
                  // ativas; a escolha da professora nunca e sobrescrita e a troca continua livre.
                  if (!editando && e.target.value && !materiaId) {
                    const daTurma = turmas.find((t) => String(t.id) === e.target.value)?.materiaId;
                    if (daTurma && materias.some((m) => m.id === daTurma)) setMateriaId(String(daTurma));
                  }
                }}
              >
                <option value="">Atendimento individual</option>
                {turmas.map((t) => (
                  <option key={t.id} value={t.id}>
                    {t.nome}
                  </option>
                ))}
              </select>
            </div>
            {!turmaId && (
              <div className="field">
                <label>
                  Aluno<span className="req">*</span>
                </label>
                <select required={!turmaId} disabled={somenteDescricao} value={alunoId} onChange={(e) => setAlunoId(e.target.value)}>
                  <option value="">Selecione...</option>
                  {alunos.map((a) => (
                    <option key={a.id} value={a.id}>
                      {a.nome} (RA {a.ra})
                    </option>
                  ))}
                </select>
              </div>
            )}
          </div>
          <div className="field" style={{ marginTop: 15 }}>
            <label>Descrição (opcional)</label>
            <input value={descricao} onChange={(e) => setDescricao(e.target.value)} />
          </div>
        </div>

        <div className="form-section">
          <div className="fs-title">
            <span className="fs-num">2</span> Data e horário
          </div>
          {!editando && (
            <label className="recorrencia-opcao" style={{ marginBottom: 12 }}>
              <input type="checkbox" checked={repetir} onChange={(e) => alternarRepetir(e.target.checked)} />
              Repetir esta aula toda semana
            </label>
          )}
          {repetir ? (
            <RecorrenciaAulas
              dados={recorrencia}
              onChange={mudarRecorrencia}
              previa={previa}
              carregandoPrevia={carregandoPrevia}
              onPrevia={verPrevia}
              erroPrevia={erroPrevia}
            />
          ) : (
            <div className="field-grid">
              <div className="field">
                <label>
                  Data<span className="req">*</span>
                </label>
                <DateInput required disabled={somenteDescricao} value={dataInicio} onChange={setDataInicio} />
              </div>
              <div className="field">
                <label>
                  Horário início<span className="req">*</span>
                </label>
                <TimeInput required disabled={somenteDescricao} value={horaInicio} onChange={setHoraInicio} />
              </div>
              <div className="field">
                <label>
                  Horário fim<span className="req">*</span>
                </label>
                <TimeInput required disabled={somenteDescricao} value={horaFim} onChange={setHoraFim} />
              </div>
            </div>
          )}
        </div>

        <div className="form-actions">
          <button
            type="button"
            className="btn btn-ghost"
            onClick={() => (onCancelar ? onCancelar() : router.push(editando && aula ? `/aulas/${aula.id}` : "/aulas"))}
          >
            Cancelar
          </button>
          <button type="submit" className="btn btn-primary" disabled={salvando || (repetir && previa?.podeCriar === false)}>
            {salvando ? "Salvando..." : editando ? "Salvar alterações" : repetir ? "Agendar aulas" : "Agendar aula"}
          </button>
        </div>
      </form>
    </div>
  );
}
