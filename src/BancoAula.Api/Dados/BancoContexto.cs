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

        DadosIniciais.Popular(modelo);
    }
}
