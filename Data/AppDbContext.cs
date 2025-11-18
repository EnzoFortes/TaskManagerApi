using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Models;

namespace TaskManagerApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Compromisso> Compromissos { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }
        public DbSet<Notificacao> Notificacoes { get; set; }
        public DbSet<GerenciadorCompromissos> GerenciadorCompromissos { get; set; }
        public DbSet<GerenciadorNotificacoes> GerenciadorNotificacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // tabelas -> nomes do dump
            modelBuilder.Entity<Usuario>().ToTable("usuarios");
            modelBuilder.Entity<Compromisso>().ToTable("compromissos");
            modelBuilder.Entity<Evento>().ToTable("eventos");
            modelBuilder.Entity<Tarefa>().ToTable("tarefas");
            modelBuilder.Entity<Notificacao>().ToTable("notificacoes");
            modelBuilder.Entity<GerenciadorCompromissos>().ToTable("gerenciador_compromissos");
            modelBuilder.Entity<GerenciadorNotificacoes>().ToTable("gerenciador_notificacoes");

            // Chaves (PK são inferidas pelas propriedades Id)

            // Relacionamentos
            modelBuilder.Entity<Compromisso>()
                .HasOne(c => c.Usuario)
                .WithMany(u => u.Compromissos)
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Evento>()
                .HasOne(e => e.Usuario)
                .WithMany()
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Tarefa>()
                .HasOne(t => t.Usuario)
                .WithMany()
                .HasForeignKey(t => t.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notificacao>()
                .HasOne(n => n.Compromisso)
                .WithMany()
                .HasForeignKey(n => n.CompromissoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GerenciadorCompromissos>()
                .HasOne(gc => gc.Usuario)
                .WithMany()
                .HasForeignKey(gc => gc.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GerenciadorCompromissos>()
                .HasOne(gc => gc.Compromisso)
                .WithMany()
                .HasForeignKey(gc => gc.CompromissoId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GerenciadorNotificacoes>()
                .HasOne(gn => gn.Usuario)
                .WithMany()
                .HasForeignKey(gn => gn.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<GerenciadorNotificacoes>()
                .HasOne(gn => gn.Notificacao)
                .WithMany()
                .HasForeignKey(gn => gn.NotificacaoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
