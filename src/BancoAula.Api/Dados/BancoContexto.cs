using BancoAula.Api.Modelos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Dados;

public class BancoContexto : DbContext
{
    public BancoContexto(DbContextOptions<BancoContexto> opcoes) : base(opcoes)
    {
    }

    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Cartao> Cartoes => Set<Cartao>();
    public DbSet<CompraCartao> ComprasCartao => Set<CompraCartao>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configuracao)
    {
        // todo decimal do modelo vira DECIMAL(12,2) e todo enum é gravado como texto
        configuracao.Properties<decimal>().HavePrecision(12, 2);
        configuracao.Properties<Enum>().HaveConversion<string>().HaveMaxLength(30);
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.Entity<Agencia>(agencia =>
        {
            agencia.Property(a => a.Nome).HasMaxLength(100);
            agencia.Property(a => a.Cidade).HasMaxLength(60);
        });

        modelo.Entity<Cliente>(cliente =>
        {
            cliente.Property(c => c.Nome).HasMaxLength(100);
            cliente.Property(c => c.Cpf).HasMaxLength(11).IsFixedLength();
            cliente.Property(c => c.Email).HasMaxLength(100);
            cliente.Property(c => c.Cidade).HasMaxLength(60);
            cliente.HasIndex(c => c.Cpf).IsUnique();
        });

        modelo.Entity<Conta>(conta =>
        {
            conta.Property(c => c.Numero).HasMaxLength(20);
            conta.HasIndex(c => c.Numero).IsUnique();

            // se duas operações alterarem a mesma conta ao mesmo tempo, a segunda falha
            // com DbUpdateConcurrencyException (409 no middleware) em vez de sobrescrever o saldo
            conta.Property(c => c.RowVersion).IsRowVersion();

            // Restrict: o banco não deixa apagar cliente ou agência que ainda tenham contas
            conta.HasOne(c => c.Cliente)
                .WithMany(cl => cl.Contas)
                .HasForeignKey(c => c.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            conta.HasOne(c => c.Agencia)
                .WithMany(a => a.Contas)
                .HasForeignKey(c => c.AgenciaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelo.Entity<Transacao>(transacao =>
        {
            transacao.Property(t => t.Descricao).HasMaxLength(200);

            transacao.HasOne(t => t.Conta)
                .WithMany(c => c.Transacoes)
                .HasForeignKey(t => t.ContaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelo.Entity<Emprestimo>(emprestimo =>
        {
            // a taxa não é valor monetário: 0,0175 precisa de 4 casas decimais
            emprestimo.Property(e => e.TaxaJurosMensal).HasPrecision(5, 4);
            emprestimo.Property(e => e.MotivoRecusa).HasMaxLength(300);

            // garante no banco um único empréstimo em aberto por cliente, mesmo com pedidos simultâneos
            emprestimo.HasIndex(e => e.ClienteId)
                .IsUnique()
                .HasFilter("[Status] = 'Aprovado'")
                .HasDatabaseName("IX_Emprestimos_UmEmAbertoPorCliente");

            emprestimo.HasOne(e => e.Cliente)
                .WithMany(c => c.Emprestimos)
                .HasForeignKey(e => e.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            emprestimo.HasOne(e => e.Conta)
                .WithMany()
                .HasForeignKey(e => e.ContaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelo.Entity<Parcela>(parcela =>
        {
            // não pode existir duas "parcela 3" no mesmo empréstimo
            parcela.HasIndex(p => new { p.EmprestimoId, p.Numero }).IsUnique();

            // Cascade: a parcela não existe sem o empréstimo
            parcela.HasOne(p => p.Emprestimo)
                .WithMany(e => e.Parcelas)
                .HasForeignKey(p => p.EmprestimoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelo.Entity<Cartao>(cartao =>
        {
            cartao.Property(c => c.Numero).HasMaxLength(16).IsFixedLength();
            cartao.HasIndex(c => c.Numero).IsUnique();
            cartao.Property(c => c.NomeImpresso).HasMaxLength(60);

            // garante no banco um único cartão ativo por conta, mesmo com emissões ou desbloqueios simultâneos
            cartao.HasIndex(c => c.ContaId)
                .IsUnique()
                .HasFilter("[Status] = 'Ativo'")
                .HasDatabaseName("IX_Cartoes_UmAtivoPorConta");

            // duas compras ao mesmo tempo no mesmo cartão: a segunda recebe 409 em vez de estourar o limite
            cartao.Property(c => c.RowVersion).IsRowVersion();

            cartao.HasOne(c => c.Conta)
                .WithMany()
                .HasForeignKey(c => c.ContaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelo.Entity<CompraCartao>(compra =>
        {
            compra.Property(c => c.Descricao).HasMaxLength(200);

            // Cascade: a compra não existe sem o cartão
            compra.HasOne(c => c.Cartao)
                .WithMany(c => c.Compras)
                .HasForeignKey(c => c.CartaoId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        DadosIniciais.Popular(modelo);
    }
}
