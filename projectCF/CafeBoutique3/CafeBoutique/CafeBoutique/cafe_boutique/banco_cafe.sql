create database dbCafeBoutique;
use dbCafeBoutique; 

create table tbEndereco(
ID_End int primary key,
CEP char(8) not null,
Numero varchar(10) not null,
logradouro varchar(100) not null,
Complemento varchar(60) not null,
UF char(2) not null,
Bairro varchar(60) not null
);

create table tbFornecedor(
CNPJ char(14) not null,
Contato varchar(15) unique not null,
EmailFor varchar(100) unique,
NomeFor varchar(100) not null,
CategoriaFor varchar(50) not null,
OBS_For varchar(200) null,
ID_End int not null,
ID_Fornecedor int not null,
primary key (ID_Fornecedor,CNPJ)
);

create table tbCliente(
Id_Cli int not null,
NomeCli varchar(100) not null,
CPF_Cli char(11) unique not null, 
Tel bigint unique not null, 
EmailCli varchar(100) unique not null,
SenhaCli varchar(10) unique,
Genero char(1) not null, 
Data_Cadastro date not null, 
Data_Nasc date not null, 
ID_Pedido int not null, 
ID_End Int not null,
primary key (Id_Cli,CPF_Cli)
);

create table Tbfuncionario(
NomeFun varchar(100) not null,
Tell bigint unique not null,
Admissao date not null, 
Cargo varchar(50) not null, 
Salario decimal(10,2),
EmailFun varchar(100) unique not null,
SenhaFun varchar(10) unique,
Cpf_fun char(11) unique not null,
ID_Funcinario int primary key, 
Jornada varchar(50) null,
ID_End int not null
);

create table TbPedido(
Estado_Pedido varchar(20) not null, 
Num_Fiscal varchar(9) not null,
OBS varchar(200) null,
Serie_Fiscal varchar(3),
ID_Pedido int primary key, 
Data_Pedido date not null, 
Total decimal(10,2) not null,
Pag varchar(20) null,
ID_CLi int not null,
ID_Funcionario int  not null,
ID_Item int  not null
);

create table TbItemPedido(
ID_Item int primary key, 
Qnt int null, 
Valor_Uni decimal(10,2) not null,
ID_Produto int not null, 
ID_Pedido int not null
);

create table TbProduto(
Preco_Venda decimal(10,2) not null,
Descricao text not null,
Validade date not null,
CNPJ int not null,
Nome varchar (100) not null,
Categoria varchar (50) not null,
ID_Produto int primary key,
Preco_Custo decimal (10,2) not null,
Estoque int null,
Unidade_Medida varchar (20) not null,
OBS varchar (200) null,
ID_Item int Not null,
ID_Fornecedor int not null
); 

alter table tbCliente add foreign key (ID_Pedido) references tbPedido(ID_Pedido);
alter table tbCliente add foreign key (ID_End) references tbEndereco(ID_End);
alter table tbFornecedor add foreign key (ID_End) references tbEndereco(ID_End);
alter table tbFuncionario add  foreign key (ID_End) references tbEndereco(ID_End);
alter table tbPedido add foreign key (ID_Cli) references tbCliente(ID_Cli);
alter table tbPedido add foreign key (ID_Funcionario) references tbFuncionario(ID_Funcinario);
alter table tbPedido add foreign key (ID_Item) references tbItemPedido(ID_Item);
alter table tbItemPedido add foreign key (ID_Pedido) references tbPedido(ID_Pedido);
alter table tbItemPedido add foreign key (ID_Produto) references tbProduto(ID_Produto);
alter table tbProduto add foreign key (ID_Item) references tbItemPedido(ID_Item);
alter table tbProduto add foreign key (ID_Fornecedor) references tbFornecedor(ID_Fornecedor);
