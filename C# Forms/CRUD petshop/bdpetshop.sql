-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 08/12/2025 às 16:07
-- Versão do servidor: 10.4.32-MariaDB
-- Versão do PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `bdpetshop`
--
CREATE DATABASE IF NOT EXISTS `bdpetshop` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `bdpetshop`;

-- --------------------------------------------------------

--
-- Estrutura para tabela `cliente`
--

DROP TABLE IF EXISTS `cliente`;
CREATE TABLE `cliente` (
  `cpf` varchar(30) NOT NULL,
  `nome` varchar(50) NOT NULL,
  `telefone` varchar(30) NOT NULL,
  `cep` varchar(18) NOT NULL,
  `nome_do_animal` varchar(20) NOT NULL,
  `idade` int(10) NOT NULL,
  `genero` varchar(20) NOT NULL,
  `email` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `cliente`
--

INSERT INTO `cliente` (`cpf`, `nome`, `telefone`, `cep`, `nome_do_animal`, `idade`, `genero`, `email`) VALUES
('   ,   ,   /', '', '(  )      -', '     -', '', 0, '', ''),
('123,456,789/01', 'vinius pedro', '(14) 99762-477', '98751-398', 'boi', 73, 'geladeira 2 portas p', 'djibhun h8e ruinh@gmail.com'),
('200,150,128/51', 'pedro', '(14) 99214-1241', '95102-985', 'jose', 14, 'aviao', 'huinerh2iu@gmkaof.com'),
('534,424,546/54', 'maciel', '(14) 52982-8928', '15558-055', 'valter', 52, 'transformer', 'maciel@hotmail.coim'),
('598,252,682/98', 'vinius pedro', '(14) 99762-477', '     -', '73', 73, 'geladeira 2 portas p', 'djibhun h8e ruinh@gmail.com');

-- --------------------------------------------------------

--
-- Estrutura para tabela `itensservico`
--

DROP TABLE IF EXISTS `itensservico`;
CREATE TABLE `itensservico` (
  `idItem` int(11) NOT NULL,
  `IdServico` int(11) NOT NULL,
  `idTipoServico` int(11) NOT NULL,
  `quantServ` int(11) NOT NULL,
  `valorItens` double(5,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estrutura para tabela `servico`
--

DROP TABLE IF EXISTS `servico`;
CREATE TABLE `servico` (
  `idServico` int(11) NOT NULL,
  `data` date NOT NULL,
  `valor` double(5,2) NOT NULL,
  `IDcliente` varchar(30) NOT NULL,
  `cpfCliente` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- --------------------------------------------------------

--
-- Estrutura para tabela `tiposerv`
--

DROP TABLE IF EXISTS `tiposerv`;
CREATE TABLE `tiposerv` (
  `CodTipo` int(11) NOT NULL,
  `descricaoserv` varchar(40) NOT NULL,
  `valorserv` double(6,2) NOT NULL,
  `tipoAnimal` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `tiposerv`
--

INSERT INTO `tiposerv` (`CodTipo`, `descricaoserv`, `valorserv`, `tipoAnimal`) VALUES
(1, 'Banho e Tosa Higiênica', 50.00, 'Cão'),
(2, 'Vacinação Anual', 120.00, 'Gato'),
(3, 'Consulta Veterinária Básica', 80.00, 'Cão ou Gato'),
(4, 'Adestramento Básico', 200.00, 'Cão'),
(5, 'Hospedagem Diária', 70.00, 'Gato');

-- --------------------------------------------------------

--
-- Estrutura para tabela `usuario`
--

DROP TABLE IF EXISTS `usuario`;
CREATE TABLE `usuario` (
  `Login` varchar(20) NOT NULL,
  `Senha` varchar(10) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `usuario`
--

INSERT INTO `usuario` (`Login`, `Senha`) VALUES
('cupuintorolla', '8877'),
('maciel', '12345'),
('vinicius', 'joaodoolei');

-- --------------------------------------------------------

--
-- Estrutura para tabela `vendas`
--

DROP TABLE IF EXISTS `vendas`;
CREATE TABLE `vendas` (
  `idvenda` int(11) NOT NULL,
  `ValorServ` decimal(10,2) NOT NULL,
  `Animal` varchar(10) NOT NULL,
  `NomeServ` varchar(40) NOT NULL,
  `ValorTotal` double(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Despejando dados para a tabela `vendas`
--

INSERT INTO `vendas` (`idvenda`, `ValorServ`, `Animal`, `NomeServ`, `ValorTotal`) VALUES
(1, 70.00, 'Gato', 'Hospedagem Diária', 880.00),
(2, 120.00, 'Gato', 'Vacinação Anual', 520.00);

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `cliente`
--
ALTER TABLE `cliente`
  ADD PRIMARY KEY (`cpf`);

--
-- Índices de tabela `itensservico`
--
ALTER TABLE `itensservico`
  ADD PRIMARY KEY (`idItem`),
  ADD KEY `IdServico` (`IdServico`),
  ADD KEY `idTipoServico` (`idTipoServico`);

--
-- Índices de tabela `servico`
--
ALTER TABLE `servico`
  ADD PRIMARY KEY (`idServico`),
  ADD KEY `cpfCliente` (`cpfCliente`);

--
-- Índices de tabela `tiposerv`
--
ALTER TABLE `tiposerv`
  ADD PRIMARY KEY (`CodTipo`);

--
-- Índices de tabela `usuario`
--
ALTER TABLE `usuario`
  ADD PRIMARY KEY (`Login`);

--
-- Índices de tabela `vendas`
--
ALTER TABLE `vendas`
  ADD PRIMARY KEY (`idvenda`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `itensservico`
--
ALTER TABLE `itensservico`
  MODIFY `idItem` int(11) NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT de tabela `tiposerv`
--
ALTER TABLE `tiposerv`
  MODIFY `CodTipo` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Restrições para tabelas despejadas
--

--
-- Restrições para tabelas `itensservico`
--
ALTER TABLE `itensservico`
  ADD CONSTRAINT `itensservico_ibfk_1` FOREIGN KEY (`IdServico`) REFERENCES `servico` (`idServico`),
  ADD CONSTRAINT `itensservico_ibfk_2` FOREIGN KEY (`idTipoServico`) REFERENCES `tiposerv` (`CodTipo`);

--
-- Restrições para tabelas `servico`
--
ALTER TABLE `servico`
  ADD CONSTRAINT `servico_ibfk_1` FOREIGN KEY (`cpfCliente`) REFERENCES `cliente` (`cpf`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
