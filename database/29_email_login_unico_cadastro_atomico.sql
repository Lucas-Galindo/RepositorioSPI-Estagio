-- ============================================================
-- Arquivo: 29_email_login_unico_cadastro_atomico.sql
-- Sistema: SPI - Sistema para Professoras Independentes
-- Descricao: E-mail de login unico e cadastro de aluno atomico (specs/080-email-login-unico).
--            1) Pre-checagem: se ja houver e-mail repetido entre alunos, PARA com a lista e nao altera nada.
--            2) Indice unico uq_alunos_email (varios alunos sem e-mail continuam permitidos: NULL repete).
--            3) sp_cadastrar_aluno passa a receber o endereco (do aluno e do responsavel) e a turma e a gravar TUDO
--               numa transacao so, com ROLLBACK em qualquer erro. A logica fica na procedure (e nao num commit do
--               EF) porque ela gera o RA com FOR UPDATE e ja usa START TRANSACTION/COMMIT: no MySQL um START
--               TRANSACTION dentro de uma transacao aberta faz commit implicito da externa, entao uma transacao do
--               EF em volta nao daria atomicidade. O ROLLBACK tambem desfaz o incremento do contador de RA.
-- Seguranca: nao apaga nada e nao altera nenhum dado existente: so cria um indice (depois de checar que nao ha
--            repeticao) e recria uma procedure. Pode ser executado mais de uma vez. Fazer backup antes
--            (database/backup).
-- Nao muda: uq_professor_email, a tabela admin, uq_alunos_cpf e uq_alunos_ra.
-- Pre-requisito: executar 01 a 23 e 25 antes deste bloco (13 cria as colunas de endereco usadas aqui).
-- ============================================================

USE spi_db;

DELIMITER $$

-- 1) Pre-checagem de e-mail repetido entre alunos (procedure temporaria; so existe durante este script).
DROP PROCEDURE IF EXISTS sp_tmp_080_verificar_email_alunos$$
CREATE PROCEDURE sp_tmp_080_verificar_email_alunos()
BEGIN
    DECLARE v_repetidos TEXT;

    SELECT GROUP_CONCAT(email ORDER BY email SEPARATOR ', ') INTO v_repetidos
    FROM (SELECT email FROM alunos WHERE email IS NOT NULL GROUP BY email HAVING COUNT(*) > 1) r;

    IF v_repetidos IS NOT NULL THEN
        SET v_repetidos = CONCAT('Ha e-mails repetidos entre alunos (corrija antes de rodar a migracao 29): ', LEFT(v_repetidos, 400));
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = v_repetidos;
    END IF;
END$$

CALL sp_tmp_080_verificar_email_alunos()$$
DROP PROCEDURE sp_tmp_080_verificar_email_alunos$$

-- 2) Indice unico do e-mail do aluno (so se ainda nao existir).
SET @existe_indice := (
    SELECT COUNT(*) FROM information_schema.TABLE_CONSTRAINTS
    WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'alunos' AND CONSTRAINT_NAME = 'uq_alunos_email'
)$$
SET @sql := IF(@existe_indice = 0,
    'ALTER TABLE alunos ADD CONSTRAINT uq_alunos_email UNIQUE (email)',
    'SELECT ''indice uq_alunos_email ja existe'' AS aviso')$$
PREPARE stmt FROM @sql$$
EXECUTE stmt$$
DEALLOCATE PREPARE stmt$$

-- 3) Cadastro de aluno atomico: dados basicos + endereco + matricula na turma numa transacao so.
DROP PROCEDURE IF EXISTS sp_cadastrar_aluno$$
CREATE PROCEDURE sp_cadastrar_aluno(
    IN  p_nome VARCHAR(150),
    IN  p_cpf VARCHAR(14),
    IN  p_telefone_aluno VARCHAR(20),
    IN  p_telefone_responsavel VARCHAR(20),
    IN  p_email VARCHAR(150),
    IN  p_senha VARCHAR(255),
    IN  p_email_responsavel VARCHAR(150),
    IN  p_valor_aula DECIMAL(10,2),
    IN  p_cep VARCHAR(8),
    IN  p_rua VARCHAR(150),
    IN  p_numero VARCHAR(10),
    IN  p_complemento VARCHAR(100),
    IN  p_bairro VARCHAR(100),
    IN  p_cidade VARCHAR(100),
    IN  p_estado VARCHAR(2),
    IN  p_responsavel_mesmo_endereco BOOLEAN,
    IN  p_responsavel_cep VARCHAR(8),
    IN  p_responsavel_rua VARCHAR(150),
    IN  p_responsavel_numero VARCHAR(10),
    IN  p_responsavel_complemento VARCHAR(100),
    IN  p_responsavel_bairro VARCHAR(100),
    IN  p_responsavel_cidade VARCHAR(100),
    IN  p_responsavel_estado VARCHAR(2),
    IN  p_turma_id INT,
    OUT p_novo_id INT,
    OUT p_novo_ra VARCHAR(20)
)
sp_cadastrar_aluno_block: BEGIN
    DECLARE v_ano INT;
    DECLARE v_semestre TINYINT;
    DECLARE v_sequencial INT;
    DECLARE v_sequencial_str VARCHAR(3);

    -- Qualquer erro desfaz TUDO (aluno, matricula e o incremento do contador de RA) e relanca o erro.
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    SET v_ano = YEAR(CURDATE());
    SET v_semestre = IF(MONTH(CURDATE()) <= 6, 1, 2);

    START TRANSACTION;

    INSERT INTO ra_controle (ano, semestre, ultimo_sequencial)
    VALUES (v_ano, v_semestre, 0)
    ON DUPLICATE KEY UPDATE ano = ano;

    -- FOR UPDATE bloqueia a linha do contador ate o COMMIT: dois cadastros simultaneos nunca geram o mesmo RA.
    SELECT ultimo_sequencial INTO v_sequencial
    FROM ra_controle
    WHERE ano = v_ano AND semestre = v_semestre
    FOR UPDATE;

    SET v_sequencial = v_sequencial + 1;

    UPDATE ra_controle
    SET ultimo_sequencial = v_sequencial
    WHERE ano = v_ano AND semestre = v_semestre;

    SET v_sequencial_str = LPAD(v_sequencial, 3, '0');
    SET p_novo_ra = CONCAT(CAST(v_ano AS CHAR(4)), CAST(v_semestre AS CHAR(1)), v_sequencial_str);

    INSERT INTO alunos (
        ra, nome, cpf, telefone_aluno, telefone_responsavel,
        email, senha, email_responsavel, valor_aula, frequencia, ativo,
        cep, rua, numero, complemento, bairro, cidade, estado,
        responsavel_mesmo_endereco, responsavel_cep, responsavel_rua, responsavel_numero,
        responsavel_complemento, responsavel_bairro, responsavel_cidade, responsavel_estado
    ) VALUES (
        p_novo_ra, p_nome, p_cpf, p_telefone_aluno, p_telefone_responsavel,
        p_email, p_senha, p_email_responsavel, p_valor_aula, 0, TRUE,
        p_cep, p_rua, p_numero, p_complemento, p_bairro, p_cidade, p_estado,
        p_responsavel_mesmo_endereco, p_responsavel_cep, p_responsavel_rua, p_responsavel_numero,
        p_responsavel_complemento, p_responsavel_bairro, p_responsavel_cidade, p_responsavel_estado
    );

    SET p_novo_id = LAST_INSERT_ID();

    IF p_turma_id IS NOT NULL THEN
        INSERT INTO alunos_turma (aluno_id, turma_id) VALUES (p_novo_id, p_turma_id);
    END IF;

    COMMIT;
END$$

DELIMITER ;
