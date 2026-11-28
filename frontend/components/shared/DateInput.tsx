"use client";

import { useEffect, useId, useRef, useState, type CSSProperties } from "react";
import { Calendario } from "@/components/shared/Calendario";
import { Icon } from "@/components/shared/Icon";
import { problemaDaData, textoDataParaIso } from "@/lib/calendario";

/**
 * Parsing manual de string (nunca `new Date()`), mesma tecnica de `lib/format.ts`:
 * `new Date("yyyy-MM-dd")` e interpretado como UTC meia-noite e pode exibir o dia
 * anterior/seguinte dependendo do fuso do navegador.
 */
function isoParaTexto(iso: string): string {
  if (!iso) return "";
  const [y, m, d] = iso.split("-");
  if (!y || !m || !d) return "";
  return `${d}/${m}/${y}`;
}

function mascarar(digitos: string): string {
  const d = digitos.slice(0, 2);
  const m = digitos.slice(2, 4);
  const y = digitos.slice(4, 8);
  let texto = d;
  if (m) texto += `/${m}`;
  if (y) texto += `/${y}`;
  return texto;
}

// specs/092
const AVISOS = {
  incompleta: "Data incompleta. Use dd/mm/aaaa.",
  inexistente: "Essa data não existe.",
} as const;

interface DateInputProps {
  value: string;
  onChange: (value: string) => void;
  required?: boolean;
  id?: string;
  className?: string;
  title?: string;
  disabled?: boolean;
  /** Rotulo de acessibilidade do campo de texto (ex.: linhas de uma tabela de parcelas). */
  ariaLabel?: string;
  /** Estilo do involucro do campo (ex.: `flex` e `minWidth` em linhas de formulario). */
  style?: CSSProperties;
  /** yyyy-MM-dd: o calendario do sistema bloqueia dias anteriores. A digitacao nao e bloqueada (o servidor valida). */
  min?: string;
}

/**
 * Campo de data mascarado dd/mm/aaaa — substitui o campo de data nativo do navegador para que o
 * formato exibido/aceito nao dependa do idioma/SO do navegador da usuaria. O valor
 * emitido/recebido continua `yyyy-MM-dd`, o mesmo contrato do input nativo que substitui.
 *
 * specs/069/070: dentro do campo ha um botao de calendario que abre o calendario proprio do sistema
 * (`Calendario`), desenhado fora do campo para nao ser cortado por modais e tabelas. O dia escolhido volta
 * ja em `yyyy-MM-dd`, entao nao ha conversao de data nem risco de dia deslocado por fuso. O campo de texto
 * continua sendo o que a usuaria ve e digita; o calendario abre no mes da data completa do TEXTO exibido
 * (texto vazio, parcial ou invalido: abre em hoje, sem mexer no que ela digitou).
 */
export function DateInput({ value, onChange, required, id, className, title, disabled, ariaLabel, style, min }: DateInputProps) {
  const [envolucro, setEnvolucro] = useState<HTMLSpanElement | null>(null);
  const botaoRef = useRef<HTMLButtonElement>(null);
  const [aberto, setAberto] = useState(false);
  const [texto, setTexto] = useState(() => isoParaTexto(value));
  const [ultimoValue, setUltimoValue] = useState(value);

  const inputRef = useRef<HTMLInputElement>(null);
  const [focado, setFocado] = useState(false);
  const idAviso = useId();

  // Ajusta o texto exibido quando o valor muda por fora (ex: reset de formulario),
  // sem useEffect — segue o padrao recomendado pelo React para "adjusting state
  // when a prop changes" (evita o set-state-in-effect / cascading renders).
  if (value !== ultimoValue) {
    setUltimoValue(value);
    setTexto(isoParaTexto(value));
  }

  function handleChange(e: React.ChangeEvent<HTMLInputElement>) {
    const digitos = e.target.value.replace(/\D/g, "").slice(0, 8);
    const mascarado = mascarar(digitos);
    setTexto(mascarado);
    if (digitos.length === 0) {
      onChange("");
      return;
    }
    const iso = textoDataParaIso(mascarado);
    if (iso) onChange(iso);
  }

  // specs/092: data que nao existe (ou pela metade) nunca e emitida; antes sumia em silencio ou virava erro do servidor.
  // A validacao nativa do navegador impede o envio do formulario, sem mudar nenhum formulario.
  const problema = disabled ? null : problemaDaData(texto);
  const aviso = problema ? AVISOS[problema] : null;
  const mostrarAviso = aviso !== null && !(problema === "incompleta" && focado);
  useEffect(() => {
    inputRef.current?.setCustomValidity(aviso ?? "");
  }, [aviso]);

  // Pelo calendario o texto e sincronizado mesmo quando o valor escolhido e o que ja valia.
  function escolher(iso: string) {
    setTexto(isoParaTexto(iso));
    onChange(iso);
  }

  function fechar() {
    setAberto(false);
    botaoRef.current?.focus();
  }

  // Campo desabilitado depois de aberto: o calendario nao fica solto.
  const calendarioAberto = aberto && !disabled;

  return (
    <span ref={setEnvolucro} className="date-wrap" style={style}>
      <input
        ref={inputRef}
        type="text"
        inputMode="numeric"
        autoComplete="off"
        placeholder="dd/mm/aaaa"
        value={texto}
        onChange={handleChange}
        onFocus={() => setFocado(true)}
        onBlur={() => setFocado(false)}
        aria-invalid={mostrarAviso || undefined}
        aria-describedby={mostrarAviso ? idAviso : undefined}
        required={required}
        disabled={disabled}
        id={id}
        title={title}
        aria-label={ariaLabel}
        className={["date-input", className].filter(Boolean).join(" ")}
        maxLength={10}
      />
      <button
        ref={botaoRef}
        type="button"
        className="date-cal-btn"
        aria-label="Abrir calendário"
        title="Abrir calendário"
        aria-haspopup="dialog"
        aria-expanded={calendarioAberto}
        disabled={disabled}
        onClick={() => setAberto((a) => !a)}
      >
        <Icon name="cal" size={14} />
      </button>
      {mostrarAviso && (
        <span id={idAviso} className="date-erro" role="alert">
          {aviso}
        </span>
      )}
      {calendarioAberto && (
        <Calendario
          modo="dia"
          valor={textoDataParaIso(texto) ?? ""}
          min={min}
          ancora={envolucro}
          aoEscolher={escolher}
          aoLimpar={() => escolher("")}
          aoFechar={fechar}
        />
      )}
    </span>
  );
}
