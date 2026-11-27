"use client";

import { useEffect, useState } from "react";
import Link from "next/link";
import { useRouter } from "next/navigation";
import { Icon } from "@/components/shared/Icon";
import { StatusPill } from "@/components/shared/StatusPill";
import { EmptyState } from "@/components/shared/EmptyState";
import { useAuth } from "@/contexts/AuthContext";
import { usePageHeader } from "@/lib/usePageHeader";
import { listarMaterias, type Materia } from "@/lib/api/materias";
import { ApiError } from "@/lib/api/client";

export default function MateriasPage() {
  usePageHeader("Matérias", "Organize as matérias que você leciona");
  const { sessao } = useAuth();
  const router = useRouter();
  const [materias, setMaterias] = useState<Materia[] | null>(null);
  const [erro, setErro] = useState("");
  const [nome, setNome] = useState("");
  // specs/090: o servidor filtra (parametro `ativo`); aqui so o estado do seletor.
  const [status, setStatus] = useState<"" | "Ativo" | "Inativo">("");

  useEffect(() => {
    if (!sessao) return;
    // So a resposta da ultima busca vale; um erro passado some quando uma nova consulta der certo.
    let atual = true;
    listarMaterias(sessao.accessToken, { nome: nome || undefined, ativo: status === "" ? undefined : status === "Ativo" })
      .then((r) => {
        if (!atual) return;
        setErro("");
        setMaterias(r);
      })
      .catch((excecao) => {
        if (atual) setErro(excecao instanceof ApiError ? excecao.message : "Não foi possível carregar as matérias.");
      });
    return () => {
      atual = false;
    };
  }, [sessao, nome, status]);

  const total = materias?.length ?? 0;
  const semFiltros = !nome && !status;

  return (
    <>
      <div className="filter-bar">
        <select className="filter-select" value={status} onChange={(e) => setStatus(e.target.value as "" | "Ativo" | "Inativo")}>
          <option value="">Status — todos</option>
          <option value="Ativo">Ativo</option>
          <option value="Inativo">Inativo</option>
        </select>
        <input className="filter-input" placeholder="Buscar por nome..." value={nome} onChange={(e) => setNome(e.target.value)} />
        {!semFiltros && (
          <button
            type="button"
            className="filter-clear"
            onClick={() => {
              setNome("");
              setStatus("");
            }}
          >
            <Icon name="x" size={12} /> Limpar filtros
          </button>
        )}
      </div>

      <div className="row-gap">
        <span className="count-text">{total} matéria(s) encontrada(s)</span>
        <Link href="/materias/novo" className="btn btn-primary">
          <Icon name="plus" size={13} /> Nova matéria
        </Link>
      </div>

      {erro && <EmptyState title="Erro ao carregar" desc={erro} />}

      {!erro && (
        <div className="table-wrap">
          {materias === null ? (
            <p className="count-text" style={{ padding: 24 }}>Carregando...</p>
          ) : total === 0 ? (
            <EmptyState
              title="Nenhuma matéria encontrada"
              desc={semFiltros ? "Cadastre a primeira matéria para começar." : "Nenhuma matéria corresponde aos filtros escolhidos."}
            />
          ) : (
            <table>
              <thead>
                <tr>
                  <th>Nome</th>
                  <th>Nível</th>
                  <th>Descrição</th>
                  <th>Status</th>
                </tr>
              </thead>
              <tbody>
                {materias.map((m) => (
                  <tr className="row-link" key={m.id} onClick={() => router.push(`/materias/${m.id}`)}>
                    <td>{m.nome}</td>
                    <td>{m.nivel ?? "—"}</td>
                    <td>{m.descricao ?? "—"}</td>
                    <td>
                      <StatusPill status={m.ativo ? "Ativo" : "Inativo"} />
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      )}
    </>
  );
}
