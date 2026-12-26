-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 26-Maio-2025 às 16:23
-- Versão do servidor: 10.4.27-MariaDB
-- versão do PHP: 8.2.0

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `escola`
--
CREATE DATABASE IF NOT EXISTS `escola` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `escola`;

-- --------------------------------------------------------

--
-- Estrutura da tabela `tbaluno`
--

DROP TABLE IF EXISTS `tbaluno`;
CREATE TABLE `tbaluno` (
  `Aluld` int(11) NOT NULL,
  `Alulome` varchar(60) NOT NULL,
  `AluNascimento` date NOT NULL,
  `AluCurso` varchar(40) NOT NULL,
  `AluEmail` varchar(80) NOT NULL,
  `AluEndereco` varchar(100) DEFAULT NULL,
  `AluCidade` varchar(40) DEFAULT NULL,
  `AluUF` char(2) DEFAULT NULL,
  `AluCEP` varchar(9) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Extraindo dados da tabela `tbaluno`
--

INSERT INTO `tbaluno` (`Aluld`, `Alulome`, `AluNascimento`, `AluCurso`, `AluEmail`, `AluEndereco`, `AluCidade`, `AluUF`, `AluCEP`) VALUES
(1, 'Ana Clara Silva', '2005-03-12', 'Matemática', 'ana@email.com', 'Rua das Flores, 123', 'Chavantes', 'SP', '19270-000'),
(2, 'Carlos Eduardo Santos', '2004-07-25', 'Física', 'carlos@email.com', 'Av. Brasil, 456', 'Chavantes', 'SP', '19270-000'),
(3, 'Juliana Costa Pereira', '2005-11-30', 'Química', 'juliana@email.com', 'Rua do Sol, 789', 'Chavantes', 'SP', '19270-000'),
(4, 'Lucas Martins Oliveira', '2005-02-18', 'Biologia', 'lucas@email.com', 'Rua das Palmeiras, 101', 'Chavantes', 'SP', '19270-000'),
(5, 'Mariana Souza Lima', '2005-09-05', 'Geografia', 'mariana@email.com', 'Rua dos Jasmins, 202', 'Chavantes', 'SP', '19270-000'),
(6, 'Pedro Henrique Silva', '2005-04-22', 'História', 'pedro@email.com', 'Rua das Orquídeas, 303', 'Chavantes', 'SP', '19270-000'),
(7, 'Roberta Almeida Costa', '2005-08-15', 'Filosofia', 'roberta@email.com', 'Rua dos Lírios, 404', 'Chavantes', 'SP', '19270-000'),
(8, 'Thiago Ramos Pereira', '2005-01-10', 'Educação Física', 'thiago@email.com', 'Rua das Violetas, 505', 'Chavantes', 'SP', '19270-000'),
(9, 'Vanessa Rodrigues Lima', '2005-06-28', 'Artes', 'vanessa@email.com', 'Rua dos Cravos, 606', 'Chavantes', 'SP', '19270-000'),
(10, 'Wellington Silva Costa', '2005-12-03', 'Música', 'wellington@email.com', 'Rua dos Girassóis, 707', 'Chavantes', 'SP', '19270-000');

-- --------------------------------------------------------

--
-- Estrutura da tabela `tbfuncionario`
--

DROP TABLE IF EXISTS `tbfuncionario`;
CREATE TABLE `tbfuncionario` (
  `FuncId` int(11) NOT NULL,
  `FuncNome` varchar(60) NOT NULL,
  `FuncCargo` varchar(40) NOT NULL,
  `FuncEmail` varchar(80) NOT NULL,
  `FuncEndereco` varchar(100) DEFAULT NULL,
  `FuncCidade` varchar(40) DEFAULT NULL,
  `FuncUF` char(2) DEFAULT NULL,
  `FuncCEP` varchar(9) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Extraindo dados da tabela `tbfuncionario`
--

INSERT INTO `tbfuncionario` (`FuncId`, `FuncNome`, `FuncCargo`, `FuncEmail`, `FuncEndereco`, `FuncCidade`, `FuncUF`, `FuncCEP`) VALUES
(1, 'João Pereira', 'Secretário(a)', 'joao@email.com', 'Rua das Palmeiras, 101', 'Chavantes', 'SP', '19270-000'),
(2, 'Maria Santos', 'Inspetor(a)', 'maria@email.com', 'Av. Brasil, 202', 'Chavantes', 'SP', '19270-000'),
(3, 'Carlos Oliveira', 'Coordenador(a)', 'carlos@email.com', 'Rua dos Jasmins, 303', 'Chavantes', 'SP', '19270-000'),
(4, 'Fernanda Costa', 'Porteiro(a)', 'fernanda@email.com', 'Rua dos Lírios, 404', 'Chavantes', 'SP', '19270-000'),
(5, 'Roberta Lima', 'Auxiliar de Limpeza', 'roberta@email.com', 'Rua dos Girassóis, 505', 'Chavantes', 'SP', '19270-000'),
(6, 'Lucas Martins', 'Secretário(a)', 'lucas@email.com', 'Rua das Violetas, 606', 'Chavantes', 'SP', '19270-000'),
(7, 'Juliana Costa', 'Inspetor(a)', 'juliana@email.com', 'Rua dos Cravos, 707', 'Chavantes', 'SP', '19270-000'),
(8, 'Pedro Henrique', 'Coordenador(a)', 'pedro@email.com', 'Rua das Orquídeas, 808', 'Chavantes', 'SP', '19270-000'),
(9, 'Vanessa Rodrigues', 'Porteiro(a)', 'vanessa@email.com', 'Rua dos Lírios, 909', 'Chavantes', 'SP', '19270-000'),
(10, 'Wellington Silva', 'Auxiliar de Limpeza', 'wellington@email.com', 'Rua dos Girassóis, 1010', 'Chavantes', 'SP', '19270-000');

-- --------------------------------------------------------

--
-- Estrutura da tabela `tbprofessor`
--

DROP TABLE IF EXISTS `tbprofessor`;
CREATE TABLE `tbprofessor` (
  `Profid` int(11) NOT NULL,
  `ProfNome` varchar(60) NOT NULL,
  `ProfDisciplina` varchar(40) NOT NULL,
  `ProfEmail` varchar(80) NOT NULL,
  `ProfEndereco` varchar(100) DEFAULT NULL,
  `ProfCidade` varchar(40) DEFAULT NULL,
  `ProfuF` char(2) DEFAULT NULL,
  `ProfCEP` varchar(9) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Extraindo dados da tabela `tbprofessor`
--

INSERT INTO `tbprofessor` (`Profid`, `ProfNome`, `ProfDisciplina`, `ProfEmail`, `ProfEndereco`, `ProfCidade`, `ProfuF`, `ProfCEP`) VALUES
(1, 'João José', 'Matemática', 'joao@email.com', 'Rua das Palmeiras, 101', 'Chavantes', 'SP', '19270-000'),
(2, 'Maria José', 'Física', 'maria@email.com', 'Av. Brasil, 202', 'Chavantes', 'SP', '19270-000'),
(3, 'Bruno Silva', 'Química', 'bruno@email.com', 'Rua do Sol, 303', 'Chavantes', 'SP', '19270-000'),
(4, 'José Ricardo', 'Biologia', 'jose@email.com', 'Rua das Palmeiras, 404', 'Chavantes', 'SP', '19270-000'),
(5, 'Manuela Costa', 'Geografia', 'manuela@email.com', 'Rua dos Jasmins, 505', 'Chavantes', 'SP', '19270-000'),
(6, 'Luciana Almeida', 'História', 'luciana@email.com', 'Rua dos Lírios, 606', 'Chavantes', 'SP', '19270-000'),
(7, 'Paulo Oliveira', 'Filosofia', 'paulo@email.com', 'Rua das Violetas, 707', 'Chavantes', 'SP', '19270-000'),
(8, 'Lual Costa', 'Artes', 'lual@email.com', 'Rua dos Cravos, 808', 'Chavantes', 'SP', '19270-000'),
(9, 'Antonio Marcos', 'Educação Física', 'antonio@email.com', 'Rua dos Girassóis, 909', 'Chavantes', 'SP', '19270-000'),
(10, 'Alicia Martins', 'Música', 'alicia@email.com', 'Rua das Orquídeas, 1010', 'Chavantes', 'SP', '19270-000');

--
-- Índices para tabelas despejadas
--

--
-- Índices para tabela `tbaluno`
--
ALTER TABLE `tbaluno`
  ADD PRIMARY KEY (`Aluld`),
  ADD UNIQUE KEY `AluEmail` (`AluEmail`);

--
-- Índices para tabela `tbfuncionario`
--
ALTER TABLE `tbfuncionario`
  ADD PRIMARY KEY (`FuncId`),
  ADD UNIQUE KEY `FuncEmail` (`FuncEmail`);

--
-- Índices para tabela `tbprofessor`
--
ALTER TABLE `tbprofessor`
  ADD PRIMARY KEY (`Profid`),
  ADD UNIQUE KEY `ProfEmail` (`ProfEmail`);

--
-- AUTO_INCREMENT de tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `tbaluno`
--
ALTER TABLE `tbaluno`
  MODIFY `Aluld` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `tbfuncionario`
--
ALTER TABLE `tbfuncionario`
  MODIFY `FuncId` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT de tabela `tbprofessor`
--
ALTER TABLE `tbprofessor`
  MODIFY `Profid` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
