-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Tempo de geração: 06/12/2026 às 21:26
-- Versão do servidor: 8.4.3
-- Versão do PHP: 8.5.13

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Banco de dados: `burguer_point`
--
CREATE DATABASE IF NOT EXISTS `burguer_point` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
USE `burguer_point`;

-- --------------------------------------------------------

--
-- Estrutura para tabela `categoria`
--

CREATE TABLE `categoria` (
  `id_categoria` int NOT NULL,
  `nome` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Despejando dados para a tabela `categoria`
--

INSERT INTO `categoria` (`id_categoria`, `nome`) VALUES
(1, 'Lanches'),
(2, 'Bebidas'),
(3, 'Sobremesas'),
(4, 'Acompanhamentos');

-- --------------------------------------------------------

--
-- Estrutura para tabela `item_pedido`
--

CREATE TABLE `item_pedido` (
  `id_item` int NOT NULL,
  `id_pedido` int NOT NULL,
  `id_produto` int NOT NULL,
  `quantidade` int NOT NULL,
  `preco_unitario` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Despejando dados para a tabela `item_pedido`
--

INSERT INTO `item_pedido` (`id_item`, `id_pedido`, `id_produto`, `quantidade`, `preco_unitario`) VALUES
(12, 1, 5, 1, 20.00),
(13, 1, 10, 1, 6.00),
(14, 2, 7, 1, 25.00),
(15, 2, 11, 1, 6.00),
(16, 2, 13, 1, 8.00),
(17, 3, 8, 2, 18.00),
(18, 3, 9, 1, 4.00),
(19, 4, 6, 1, 22.00),
(20, 4, 10, 1, 6.00),
(21, 5, 5, 1, 20.00),
(22, 5, 14, 1, 8.00),
(23, 7, 16, 1, 10.99),
(24, 8, 16, 1, 10.99),
(25, 8, 9, 1, 4.00),
(26, 8, 10, 1, 6.00),
(27, 8, 13, 1, 8.00),
(28, 8, 14, 1, 8.00),
(29, 8, 12, 1, 6.00),
(30, 8, 7, 1, 25.00),
(31, 8, 6, 8, 22.00),
(32, 9, 7, 1, 25.00),
(33, 9, 8, 1, 18.00),
(34, 9, 5, 1, 20.00),
(35, 9, 6, 1, 22.00),
(36, 9, 9, 1, 4.00),
(37, 9, 10, 4, 6.00),
(38, 9, 11, 1, 6.00),
(39, 9, 13, 3, 8.00),
(40, 9, 15, 2, 8.00),
(41, 9, 16, 6, 10.99);

-- --------------------------------------------------------

--
-- Estrutura para tabela `pedido`
--

CREATE TABLE `pedido` (
  `id_pedido` int NOT NULL,
  `data_pedido` datetime DEFAULT CURRENT_TIMESTAMP,
  `valor_total` decimal(10,2) DEFAULT '0.00',
  `status_pedido` varchar(30) DEFAULT 'Em andamento'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Despejando dados para a tabela `pedido`
--

INSERT INTO `pedido` (`id_pedido`, `data_pedido`, `valor_total`, `status_pedido`) VALUES
(1, '2026-12-02 16:28:12', 26.00, 'Concluído'),
(2, '2026-12-02 16:28:12', 39.00, 'Em preparo'),
(3, '2026-12-02 16:28:12', 40.00, 'Pendente'),
(4, '2026-12-02 16:28:12', 28.00, 'Em preparo'),
(5, '2026-12-02 16:28:12', 32.00, 'Concluído'),
(6, '2026-12-06 16:49:35', 0.00, 'Pendente'),
(7, '2026-12-06 17:05:01', 10.99, 'Pendente'),
(8, '2026-12-06 17:06:24', 243.99, 'Pendente'),
(9, '2026-12-06 17:09:44', 224.94, 'Pendente');

-- --------------------------------------------------------

--
-- Estrutura para tabela `produto`
--

CREATE TABLE `produto` (
  `id_produto` int NOT NULL,
  `nome` varchar(150) NOT NULL,
  `descricao` varchar(255) NOT NULL,
  `preco` decimal(10,2) NOT NULL,
  `imagem` varchar(255) DEFAULT NULL,
  `id_categoria` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Despejando dados para a tabela `produto`
--

INSERT INTO `produto` (`id_produto`, `nome`, `descricao`, `preco`, `imagem`, `id_categoria`) VALUES
(5, 'X-Cheese', 'Pão, hambúrguer, queijo e picles', 20.00, 'iconCheese.png', 1),
(6, 'X-Frango', 'Pão, frango, queijo e salada', 22.00, 'iconFrango.png', 1),
(7, 'X-Bacon', 'Pão, hambúrguer, queijo e bacon', 25.00, 'iconXBancon.png', 1),
(8, 'X-Burguer', 'Pão e hambúrguer', 18.00, 'iconXBurguer.png', 1),
(9, 'Água Mineral', 'Água mineral gelada', 4.00, 'iconAgua.png', 2),
(10, 'Coca-Cola', 'Refrigerante Coca-Cola', 6.00, 'iconCoca.png', 2),
(11, 'Pepsi', 'Refrigerante Pepsi', 6.00, 'iconPepsi.png', 2),
(12, 'Sprite', 'Refrigerante Sprite', 6.00, 'iconSprite.png', 2),
(13, 'Sorvete de Chocolate', 'Sorvete sabor chocolate', 8.00, 'iconSorvChocolate.png', 3),
(14, 'Sorvete de Morango', 'Sorvete sabor morango', 8.00, 'iconSorvMorango.png', 3),
(15, 'Sorvete de Baunilha', 'Sorvete sabor baunilha', 8.00, 'iconSorvBaunilha.png', 3),
(16, 'Batata Frita', 'Batata frita no óleo', 10.99, 'iconLancheBatata.png', 4);

--
-- Índices para tabelas despejadas
--

--
-- Índices de tabela `categoria`
--
ALTER TABLE `categoria`
  ADD PRIMARY KEY (`id_categoria`);

--
-- Índices de tabela `item_pedido`
--
ALTER TABLE `item_pedido`
  ADD PRIMARY KEY (`id_item`),
  ADD KEY `id_pedido` (`id_pedido`),
  ADD KEY `id_produto` (`id_produto`);

--
-- Índices de tabela `pedido`
--
ALTER TABLE `pedido`
  ADD PRIMARY KEY (`id_pedido`);

--
-- Índices de tabela `produto`
--
ALTER TABLE `produto`
  ADD PRIMARY KEY (`id_produto`),
  ADD KEY `id_categoria` (`id_categoria`);

--
-- AUTO_INCREMENT para tabelas despejadas
--

--
-- AUTO_INCREMENT de tabela `categoria`
--
ALTER TABLE `categoria`
  MODIFY `id_categoria` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT de tabela `item_pedido`
--
ALTER TABLE `item_pedido`
  MODIFY `id_item` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=42;

--
-- AUTO_INCREMENT de tabela `pedido`
--
ALTER TABLE `pedido`
  MODIFY `id_pedido` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT de tabela `produto`
--
ALTER TABLE `produto`
  MODIFY `id_produto` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- Restrições para tabelas despejadas
--

--
-- Restrições para tabelas `item_pedido`
--
ALTER TABLE `item_pedido`
  ADD CONSTRAINT `item_pedido_ibfk_1` FOREIGN KEY (`id_pedido`) REFERENCES `pedido` (`id_pedido`),
  ADD CONSTRAINT `item_pedido_ibfk_2` FOREIGN KEY (`id_produto`) REFERENCES `produto` (`id_produto`);

--
-- Restrições para tabelas `produto`
--
ALTER TABLE `produto`
  ADD CONSTRAINT `produto_ibfk_1` FOREIGN KEY (`id_categoria`) REFERENCES `categoria` (`id_categoria`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
