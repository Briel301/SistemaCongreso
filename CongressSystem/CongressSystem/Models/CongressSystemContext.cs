using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CongressSystem.Models;

public partial class CongressSystemContext : DbContext
{
    public CongressSystemContext()
    {
    }

    public CongressSystemContext(DbContextOptions<CongressSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Abreviatura> Abreviaturas { get; set; }

    public virtual DbSet<AsignacionCurso> AsignacionCursos { get; set; }

    public virtual DbSet<Asistencium> Asistencia { get; set; }

    public virtual DbSet<Carrera> Carreras { get; set; }

    public virtual DbSet<Ciclo> Ciclos { get; set; }

    public virtual DbSet<Congresistum> Congresista { get; set; }

    public virtual DbSet<Congreso> Congresos { get; set; }

    public virtual DbSet<Curso> Cursos { get; set; }

    public virtual DbSet<DetallePensum> DetallePensums { get; set; }

    public virtual DbSet<Exposicion> Exposicions { get; set; }

    public virtual DbSet<ExposicionCarrera> ExposicionCarreras { get; set; }

    public virtual DbSet<Facultad> Facultads { get; set; }

    public virtual DbSet<Jornadum> Jornada { get; set; }

    public virtual DbSet<Pensum> Pensums { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Semestre> Semestres { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP1_CI_AS");

        modelBuilder.Entity<Abreviatura>(entity =>
        {
            entity.HasKey(e => e.CodigoAbreviatura).HasName("PK__Abreviat__A2DA28B795469009");

            entity.ToTable("Abreviatura");

            entity.Property(e => e.CodigoAbreviatura).HasColumnName("codigo_abreviatura");
            entity.Property(e => e.Abreviatura1)
                .HasMaxLength(10)
                .HasColumnName("abreviatura");
        });

        modelBuilder.Entity<AsignacionCurso>(entity =>
        {
            entity.HasKey(e => e.IdAsignacion).HasName("PK__Asignaci__C3F7F96686E8F375");

            entity.ToTable("Asignacion_Curso");

            entity.Property(e => e.IdAsignacion).HasColumnName("id_asignacion");
            entity.Property(e => e.CodigoPersona).HasColumnName("codigo_persona");
            entity.Property(e => e.IdCiclo).HasColumnName("id_ciclo");
            entity.Property(e => e.IdDetallePensum).HasColumnName("id_detalle_pensum");

            entity.HasOne(d => d.CodigoPersonaNavigation).WithMany(p => p.AsignacionCursos)
                .HasForeignKey(d => d.CodigoPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Asignacio__codig__5812160E");

            entity.HasOne(d => d.IdCicloNavigation).WithMany(p => p.AsignacionCursos)
                .HasForeignKey(d => d.IdCiclo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Asignacio__id_ci__59063A47");

            entity.HasOne(d => d.IdDetallePensumNavigation).WithMany(p => p.AsignacionCursos)
                .HasForeignKey(d => d.IdDetallePensum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Asignacio__id_de__59FA5E80");
        });

        modelBuilder.Entity<Asistencium>(entity =>
        {
            entity.HasKey(e => e.CodigoAsistencia).HasName("PK__Asistenc__8AAAAF06C5969800");

            entity.Property(e => e.CodigoAsistencia).HasColumnName("codigo_asistencia");
            entity.Property(e => e.Calificacion).HasColumnName("calificacion");
            entity.Property(e => e.CodigoExpoCarrera).HasColumnName("codigo_expo_carrera");
            entity.Property(e => e.CodigoPersona).HasColumnName("codigo_persona");
            entity.Property(e => e.Comentario).HasColumnName("comentario");
            entity.Property(e => e.EstadoAsistencia).HasColumnName("estado_asistencia");
            entity.Property(e => e.FechaAsistencia)
                .HasColumnType("datetime")
                .HasColumnName("fecha_asistencia");
            entity.Property(e => e.FechaComentario)
                .HasColumnType("datetime")
                .HasColumnName("fecha_comentario");

            entity.HasOne(d => d.CodigoExpoCarreraNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.CodigoExpoCarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Asistenci__codig__1BC821DD");

            entity.HasOne(d => d.CodigoPersonaNavigation).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.CodigoPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Asistenci__codig__1AD3FDA4");
        });

        modelBuilder.Entity<Carrera>(entity =>
        {
            entity.HasKey(e => e.IdCarrera).HasName("PK__Carrera__82525F262C7E79C6");

            entity.ToTable("Carrera");

            entity.Property(e => e.IdCarrera).HasColumnName("id_carrera");
            entity.Property(e => e.EstadoCarrera).HasColumnName("estado_carrera");
            entity.Property(e => e.IdFacultad).HasColumnName("id_facultad");
            entity.Property(e => e.NombreCarrera)
                .HasMaxLength(100)
                .HasColumnName("nombre_carrera");

            entity.HasOne(d => d.IdFacultadNavigation).WithMany(p => p.Carreras)
                .HasForeignKey(d => d.IdFacultad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Carrera__id_facu__5CD6CB2B");
        });

        modelBuilder.Entity<Ciclo>(entity =>
        {
            entity.HasKey(e => e.IdCiclo).HasName("PK__Ciclo__A78E2FA3AB1E1E05");

            entity.ToTable("Ciclo");

            entity.Property(e => e.IdCiclo).HasColumnName("id_ciclo");
            entity.Property(e => e.EstadoCiclo).HasColumnName("estado_ciclo");
            entity.Property(e => e.NombreCiclo)
                .HasMaxLength(50)
                .HasColumnName("nombre_ciclo");
        });

        modelBuilder.Entity<Congresistum>(entity =>
        {
            entity.HasKey(e => e.CodigoCongresista).HasName("PK__Congresi__89F56E6807CE9839");

            entity.Property(e => e.CodigoCongresista).HasColumnName("codigo_congresista");
            entity.Property(e => e.BiografiaCongresista).HasColumnName("biografia_congresista");
            entity.Property(e => e.CodigoAbreviatura).HasColumnName("codigo_abreviatura");
            entity.Property(e => e.EstadoCongresista).HasColumnName("estado_congresista");
            entity.Property(e => e.FotoCongresista)
                .HasColumnType("image")
                .HasColumnName("foto_congresista");
            entity.Property(e => e.NombresCongresista)
                .HasMaxLength(50)
                .HasColumnName("nombres_congresista");
            entity.Property(e => e.ProfesionConferencista)
                .HasMaxLength(50)
                .HasColumnName("profesion_conferencista");

            entity.HasOne(d => d.CodigoAbreviaturaNavigation).WithMany(p => p.Congresista)
                .HasForeignKey(d => d.CodigoAbreviatura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Congresis__codig__5DCAEF64");
        });

        modelBuilder.Entity<Congreso>(entity =>
        {
            entity.HasKey(e => e.IdCongreso).HasName("PK__Congreso__E55C334DCFB1C568");

            entity.ToTable("Congreso", tb => tb.HasTrigger("UpdateTicket"));

            entity.Property(e => e.IdCongreso).HasColumnName("id_congreso");
            entity.Property(e => e.DescripcionCongreso)
                .HasColumnType("text")
                .HasColumnName("descripcion_congreso");
            entity.Property(e => e.DetalleFecha).HasColumnName("detalle_fecha");
            entity.Property(e => e.EstadoCongreso).HasColumnName("estado_congreso");
            entity.Property(e => e.FechaFin)
                .HasColumnType("datetime")
                .HasColumnName("fecha_fin");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("fecha_inicio");
            entity.Property(e => e.FotoDescripcion)
                .HasColumnType("image")
                .HasColumnName("foto_descripcion");
            entity.Property(e => e.IdCiclo).HasColumnName("id_ciclo");
            entity.Property(e => e.LogoCongreso)
                .HasColumnType("image")
                .HasColumnName("logo_congreso");
            entity.Property(e => e.LugarCongreso)
                .HasMaxLength(80)
                .HasColumnName("lugar_congreso");
            entity.Property(e => e.SubtituloCongreso)
                .HasColumnType("text")
                .HasColumnName("subtitulo_congreso");
            entity.Property(e => e.TituloCongreso)
                .HasMaxLength(50)
                .HasColumnName("titulo_congreso");

            entity.HasOne(d => d.IdCicloNavigation).WithMany(p => p.Congresos)
                .HasForeignKey(d => d.IdCiclo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Congreso__id_cic__5EBF139D");
        });

        modelBuilder.Entity<Curso>(entity =>
        {
            entity.HasKey(e => e.IdCurso).HasName("PK__Curso__5D3F7502FAF9C6DF");

            entity.ToTable("Curso");

            entity.Property(e => e.IdCurso).HasColumnName("id_curso");
            entity.Property(e => e.EstadoCurso).HasColumnName("estado_curso");
            entity.Property(e => e.NombreCurso)
                .HasMaxLength(50)
                .HasColumnName("nombre_curso");
        });

        modelBuilder.Entity<DetallePensum>(entity =>
        {
            entity.HasKey(e => e.IdDetallePensum).HasName("PK__Detalle___C809F1EF5141B785");

            entity.ToTable("Detalle_Pensum");

            entity.Property(e => e.IdDetallePensum).HasColumnName("id_detalle_pensum");
            entity.Property(e => e.EstadoDetallePensum).HasColumnName("estado_detalle_pensum");
            entity.Property(e => e.IdCurso).HasColumnName("id_curso");
            entity.Property(e => e.IdPensum).HasColumnName("id_pensum");

            entity.HasOne(d => d.IdCursoNavigation).WithMany(p => p.DetallePensums)
                .HasForeignKey(d => d.IdCurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_P__id_cu__5FB337D6");

            entity.HasOne(d => d.IdPensumNavigation).WithMany(p => p.DetallePensums)
                .HasForeignKey(d => d.IdPensum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_P__id_pe__60A75C0F");
        });

        modelBuilder.Entity<Exposicion>(entity =>
        {
            entity.HasKey(e => e.CodigoExposicion).HasName("PK__Exposici__62726B255A39F721");

            entity.ToTable("Exposicion");

            entity.Property(e => e.CodigoExposicion).HasColumnName("codigo_exposicion");
            entity.Property(e => e.CodigoCongresista).HasColumnName("codigo_congresista");
            entity.Property(e => e.EstadoExposicion).HasColumnName("estado_exposicion");
            entity.Property(e => e.FechaExposicion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_exposicion");
            entity.Property(e => e.IdCongreso).HasColumnName("id_congreso");
            entity.Property(e => e.NombreExposicion)
                .HasMaxLength(150)
                .HasColumnName("nombre_exposicion");
            entity.Property(e => e.SalaExposicion)
                .HasMaxLength(100)
                .HasColumnName("sala_exposicion");

            entity.HasOne(d => d.CodigoCongresistaNavigation).WithMany(p => p.Exposicions)
                .HasForeignKey(d => d.CodigoCongresista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Exposicio__codig__619B8048");

            entity.HasOne(d => d.IdCongresoNavigation).WithMany(p => p.Exposicions)
                .HasForeignKey(d => d.IdCongreso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Exposicio__id_co__628FA481");
        });

        modelBuilder.Entity<ExposicionCarrera>(entity =>
        {
            entity.HasKey(e => e.CodigoExpoCarrera).HasName("PK__Exposici__71AAF154994FF7B6");

            entity.ToTable("ExposicionCarrera", tb => 
            {
                tb.HasTrigger("Nueva_Exposicion");
                // Cambios de logica de Alan, quitar comentario si la logica se rompe
                // tb.UseSqlOutputClause(false);
            });

            entity.Property(e => e.CodigoExpoCarrera).HasColumnName("codigo_expo_carrera");
            entity.Property(e => e.CodigoExposicion).HasColumnName("codigo_exposicion");
            entity.Property(e => e.EstadoExpoCarrera).HasColumnName("estado_expo_carrera");
            entity.Property(e => e.IdCarrera).HasColumnName("id_carrera");

            entity.HasOne(d => d.CodigoExposicionNavigation).WithMany(p => p.ExposicionCarreras)
                .HasForeignKey(d => d.CodigoExposicion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Exposicio__codig__6383C8BA");

            entity.HasOne(d => d.IdCarreraNavigation).WithMany(p => p.ExposicionCarreras)
                .HasForeignKey(d => d.IdCarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Exposicio__id_ca__6477ECF3");
        });

        modelBuilder.Entity<Facultad>(entity =>
        {
            entity.HasKey(e => e.IdFacultad).HasName("PK__Facultad__B583ABCEDB2B806B");

            entity.ToTable("Facultad");

            entity.Property(e => e.IdFacultad).HasColumnName("id_facultad");
            entity.Property(e => e.EstadoFacultad).HasColumnName("estado_facultad");
            entity.Property(e => e.NombreFacultad)
                .HasMaxLength(50)
                .HasColumnName("nombre_facultad");
        });

        modelBuilder.Entity<Jornadum>(entity =>
        {
            entity.HasKey(e => e.IdJornada).HasName("PK__Jornada__6BD46D1A6A595B14");

            entity.Property(e => e.IdJornada).HasColumnName("id_jornada");
            entity.Property(e => e.EstadoJornada).HasColumnName("estado_jornada");
            entity.Property(e => e.NombreJornada)
                .HasMaxLength(50)
                .HasColumnName("nombre_jornada");
        });

        modelBuilder.Entity<Pensum>(entity =>
        {
            entity.HasKey(e => e.IdPensum).HasName("PK__Pensum__440A696449BE9867");

            entity.ToTable("Pensum");

            entity.Property(e => e.IdPensum).HasColumnName("id_pensum");
            entity.Property(e => e.EstadoPensum).HasColumnName("estado_pensum");
            entity.Property(e => e.IdCarrera).HasColumnName("id_carrera");
            entity.Property(e => e.IdJornada).HasColumnName("id_jornada");
            entity.Property(e => e.IdSemestre).HasColumnName("id_semestre");
            entity.Property(e => e.NombrePensum)
                .HasMaxLength(50)
                .HasColumnName("nombre_pensum");

            entity.HasOne(d => d.IdCarreraNavigation).WithMany(p => p.Pensums)
                .HasForeignKey(d => d.IdCarrera)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pensum__id_carre__656C112C");

            entity.HasOne(d => d.IdJornadaNavigation).WithMany(p => p.Pensums)
                .HasForeignKey(d => d.IdJornada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pensum__id_jorna__66603565");

            entity.HasOne(d => d.IdSemestreNavigation).WithMany(p => p.Pensums)
                .HasForeignKey(d => d.IdSemestre)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Pensum__id_semes__6754599E");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.ToTable("Persona", t =>
            {
                t.HasTrigger("Ingreso");
                t.HasTrigger("Cambio");
            });

            entity.HasKey(e => e.CodigoPersona).HasName("PK__Persona__CD2887CA34D1FC84");

            entity.Property(e => e.CodigoPersona).HasColumnName("codigo_persona");
            entity.Property(e => e.ApellidosPersona)
                .HasMaxLength(50)
                .HasColumnName("apellidos_persona");
            entity.Property(e => e.CarnePersona)
                .HasMaxLength(15)
                .HasColumnName("carne_persona");
            entity.Property(e => e.CodigoTicket).HasColumnName("codigo_ticket");
            entity.Property(e => e.CorreoPersona)
                .HasMaxLength(50)
                .HasColumnName("correo_persona");
            entity.Property(e => e.EstadoPersona).HasColumnName("estado_persona");
            entity.Property(e => e.IdCarrera).HasColumnName("id_carrera");
            entity.Property(e => e.IdJornada).HasColumnName("id_jornada");
            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.NombresPersona)
                .HasMaxLength(50)
                .HasColumnName("nombres_persona");
            entity.Property(e => e.PasswordPersona)
                .HasMaxLength(250)
                .HasColumnName("password_persona");
            entity.Property(e => e.UsuarioPersona)
                .HasMaxLength(50)
                .HasColumnName("usuario_persona");

            entity.HasOne(d => d.CodigoTicketNavigation).WithMany(p => p.Personas)
                .HasForeignKey(d => d.CodigoTicket)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Persona__codigo___68487DD7");

            entity.HasOne(d => d.IdCarreraNavigation).WithMany(p => p.Personas)
                .HasForeignKey(d => d.IdCarrera)
                .HasConstraintName("FK__Persona__id_carr__693CA210");

            entity.HasOne(d => d.IdJornadaNavigation).WithMany(p => p.Personas)
                .HasForeignKey(d => d.IdJornada)
                .HasConstraintName("FK_Persona_Jornada");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.Personas)
                .HasForeignKey(d => d.IdRol)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Persona__id_rol__6A30C649");
        });


        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__6ABCB5E0DB031DAC");

            entity.ToTable("Rol");

            entity.Property(e => e.IdRol).HasColumnName("id_rol");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(30)
                .HasColumnName("nombre_rol");
        });

        modelBuilder.Entity<Semestre>(entity =>
        {
            entity.HasKey(e => e.IdSemestre).HasName("PK__Semestre__B9A534AF18181F03");

            entity.ToTable("Semestre");

            entity.Property(e => e.IdSemestre).HasColumnName("id_semestre");
            entity.Property(e => e.EstadoSemestre).HasColumnName("estado_semestre");
            entity.Property(e => e.NombreSemestre)
                .HasMaxLength(50)
                .HasColumnName("nombre_semestre");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.CodigoTicket).HasName("PK__Ticket__4FFCECF7ADDF3AA2");

            entity.ToTable("Ticket");

            entity.Property(e => e.CodigoTicket).HasColumnName("codigo_ticket");
            entity.Property(e => e.EstadoTicket).HasColumnName("estado_ticket");
            entity.Property(e => e.FechaRegistro)
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdCongreso).HasColumnName("id_congreso");
            entity.Property(e => e.Ticket1)
                .HasMaxLength(30)
                .HasColumnName("ticket");

            entity.HasOne(d => d.IdCongresoNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdCongreso)
                .HasConstraintName("FK_Ticket_Congreso");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
