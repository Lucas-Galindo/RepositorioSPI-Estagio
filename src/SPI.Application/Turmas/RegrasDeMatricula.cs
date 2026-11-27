using SPI.Domain.Entities;
using SPI.Domain.Exceptions;

namespace SPI.Application.Turmas
{
    // specs/086: tres caminhos matriculam um aluno (cadastro do aluno, tela da turma e criacao de pacote) e cada um
    // conferia uma coisa. As recusas comuns ficam aqui.
    public static class RegrasDeMatricula
    {
        public const string TurmaDePacoteSemPacote = "Turma de pacote: o aluno entra pelo cadastro do pacote dele, nao por matricula direta.";

        public static void GarantirTurmaAtiva(Turma turma)
        {
            if (!turma.Ativo)
            {
                throw new ConflitoException("A turma esta excluida.");
            }
        }

        public static void GarantirAlunoAtivo(Aluno aluno)
        {
            if (!aluno.Ativo)
            {
                throw new ConflitoException("O aluno esta excluido. Reative o aluno antes de matricular.");
            }
        }
    }
}
