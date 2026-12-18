using BancoAula.Api.Modelos.Entidades;
using BancoAula.Api.Modelos.Enumeradores;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Dados;

// Carga inicial para testes e demonstração.
// Agências 1 e 2 e clientes 1 e 2 são os mesmos do BancoAula usado em aula; o resto foi acrescentado
// para ter contas e transações para testar. Os saldos batem com a soma das transações de cada conta.
public static class DadosIniciais
{
    public static void Popular(ModelBuilder modelo)
    {
        modelo.Entity<Agencia>().HasData(
            new Agencia { Id = 1, Nome = "Centro", Cidade = "Campo Grande" },
            new Agencia { Id = 2, Nome = "Moreninhas", Cidade = "Campo Grande" }
        );

        modelo.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nome = "João da Silva", Cpf = "11111111111", Cidade = "Campo Grande" },
            new Cliente { Id = 2, Nome = "Maria Oliveira", Cpf = "22222222222", Cidade = "Campo Grande" },
            new Cliente { Id = 3, Nome = "Carla Mendes", Cpf = "34567890123", Email = "carla.mendes@email.com", Cidade = "Campo Grande" },
            new Cliente { Id = 4, Nome = "Diego Rocha", Cpf = "45678901234", Email = "diego.rocha@email.com", Cidade = "Campo Grande" },
            new Cliente { Id = 5, Nome = "Eduarda Alves", Cpf = "56789012345", Email = "eduarda.alves@email.com", Cidade = "Campo Grande" }
        );

        modelo.Entity<Conta>().HasData(
            new Conta { Id = 1, ClienteId = 1, AgenciaId = 1, Numero = "10001-1", Tipo = TipoConta.Corrente, Saldo = 2500.00m, Ativa = true },
            new Conta { Id = 2, ClienteId = 1, AgenciaId = 1, Numero = "10001-2", Tipo = TipoConta.Poupanca, Saldo = 8000.00m, Ativa = true },
            new Conta { Id = 3, ClienteId = 2, AgenciaId = 2, Numero = "20001-1", Tipo = TipoConta.Corrente, Saldo = 1200.00m, Ativa = true },
            new Conta { Id = 4, ClienteId = 3, AgenciaId = 2, Numero = "20002-1", Tipo = TipoConta.Salario, Saldo = 3200.00m, Ativa = true },
            new Conta { Id = 5, ClienteId = 4, AgenciaId = 1, Numero = "30001-1", Tipo = TipoConta.Corrente, Saldo = 450.00m, Ativa = true },
            new Conta { Id = 6, ClienteId = 5, AgenciaId = 2, Numero = "30002-1", Tipo = TipoConta.Corrente, Saldo = 0.00m, Ativa = true }
        );

        modelo.Entity<Transacao>().HasData(
            new Transacao { Id = 1, ContaId = 1, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 3000.00m, DataHora = new DateTime(2026, 11, 2, 9, 0, 0) },
            new Transacao { Id = 2, ContaId = 1, Descricao = "Saque no caixa eletrônico", Tipo = TipoTransacao.Saque, Valor = 500.00m, DataHora = new DateTime(2026, 11, 5, 14, 20, 0) },
            new Transacao { Id = 3, ContaId = 2, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 8000.00m, DataHora = new DateTime(2026, 11, 2, 9, 15, 0) },
            new Transacao { Id = 4, ContaId = 3, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 1215.00m, DataHora = new DateTime(2026, 11, 3, 10, 0, 0) },
            new Transacao { Id = 5, ContaId = 3, Descricao = "Tarifa de manutenção", Tipo = TipoTransacao.Tarifa, Valor = 15.00m, DataHora = new DateTime(2026, 11, 10, 8, 0, 0) },
            new Transacao { Id = 6, ContaId = 4, Descricao = "Crédito de salário", Tipo = TipoTransacao.Deposito, Valor = 3200.00m, DataHora = new DateTime(2026, 11, 5, 7, 0, 0) },
            new Transacao { Id = 7, ContaId = 5, Descricao = "Depósito inicial", Tipo = TipoTransacao.Deposito, Valor = 450.00m, DataHora = new DateTime(2026, 11, 6, 16, 45, 0) }
        );
    }
}
