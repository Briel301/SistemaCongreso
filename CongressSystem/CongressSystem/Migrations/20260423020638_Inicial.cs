using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CongressSystem.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Abreviatura",
                columns: table => new
                {
                    codigo_abreviatura = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    abreviatura = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Abreviat__A2DA28B795469009", x => x.codigo_abreviatura);
                });

            migrationBuilder.CreateTable(
                name: "Ciclo",
                columns: table => new
                {
                    id_ciclo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_ciclo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_ciclo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ciclo__A78E2FA3AB1E1E05", x => x.id_ciclo);
                });

            migrationBuilder.CreateTable(
                name: "Curso",
                columns: table => new
                {
                    id_curso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_curso = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_curso = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Curso__5D3F7502FAF9C6DF", x => x.id_curso);
                });

            migrationBuilder.CreateTable(
                name: "Facultad",
                columns: table => new
                {
                    id_facultad = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_facultad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_facultad = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Facultad__B583ABCEDB2B806B", x => x.id_facultad);
                });

            migrationBuilder.CreateTable(
                name: "Jornada",
                columns: table => new
                {
                    id_jornada = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_jornada = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_jornada = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Jornada__6BD46D1A6A595B14", x => x.id_jornada);
                });

            migrationBuilder.CreateTable(
                name: "Rol",
                columns: table => new
                {
                    id_rol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_rol = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Rol__6ABCB5E0DB031DAC", x => x.id_rol);
                });

            migrationBuilder.CreateTable(
                name: "Semestre",
                columns: table => new
                {
                    id_semestre = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre_semestre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_semestre = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Semestre__B9A534AF18181F03", x => x.id_semestre);
                });

            migrationBuilder.CreateTable(
                name: "Congresista",
                columns: table => new
                {
                    codigo_congresista = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_abreviatura = table.Column<int>(type: "int", nullable: false),
                    nombres_congresista = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    biografia_congresista = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    foto_congresista = table.Column<byte[]>(type: "image", nullable: true),
                    profesion_conferencista = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_congresista = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Congresi__89F56E6807CE9839", x => x.codigo_congresista);
                    table.ForeignKey(
                        name: "FK__Congresis__codig__5DCAEF64",
                        column: x => x.codigo_abreviatura,
                        principalTable: "Abreviatura",
                        principalColumn: "codigo_abreviatura");
                });

            migrationBuilder.CreateTable(
                name: "Congreso",
                columns: table => new
                {
                    id_congreso = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_ciclo = table.Column<int>(type: "int", nullable: false),
                    titulo_congreso = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    subtitulo_congreso = table.Column<string>(type: "text", nullable: false),
                    fecha_inicio = table.Column<DateTime>(type: "datetime", nullable: false),
                    descripcion_congreso = table.Column<string>(type: "text", nullable: false),
                    lugar_congreso = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    logo_congreso = table.Column<byte[]>(type: "image", nullable: true),
                    estado_congreso = table.Column<bool>(type: "bit", nullable: false),
                    fecha_fin = table.Column<DateTime>(type: "datetime", nullable: false),
                    detalle_fecha = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    foto_descripcion = table.Column<byte[]>(type: "image", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Congreso__E55C334DCFB1C568", x => x.id_congreso);
                    table.ForeignKey(
                        name: "FK__Congreso__id_cic__5EBF139D",
                        column: x => x.id_ciclo,
                        principalTable: "Ciclo",
                        principalColumn: "id_ciclo");
                });

            migrationBuilder.CreateTable(
                name: "Carrera",
                columns: table => new
                {
                    id_carrera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_facultad = table.Column<int>(type: "int", nullable: false),
                    nombre_carrera = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    estado_carrera = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Carrera__82525F262C7E79C6", x => x.id_carrera);
                    table.ForeignKey(
                        name: "FK__Carrera__id_facu__5CD6CB2B",
                        column: x => x.id_facultad,
                        principalTable: "Facultad",
                        principalColumn: "id_facultad");
                });

            migrationBuilder.CreateTable(
                name: "Exposicion",
                columns: table => new
                {
                    codigo_exposicion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_congreso = table.Column<int>(type: "int", nullable: false),
                    codigo_congresista = table.Column<int>(type: "int", nullable: false),
                    nombre_exposicion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    fecha_exposicion = table.Column<DateTime>(type: "datetime", nullable: false),
                    sala_exposicion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    estado_exposicion = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Exposici__62726B255A39F721", x => x.codigo_exposicion);
                    table.ForeignKey(
                        name: "FK__Exposicio__codig__619B8048",
                        column: x => x.codigo_congresista,
                        principalTable: "Congresista",
                        principalColumn: "codigo_congresista");
                    table.ForeignKey(
                        name: "FK__Exposicio__id_co__628FA481",
                        column: x => x.id_congreso,
                        principalTable: "Congreso",
                        principalColumn: "id_congreso");
                });

            migrationBuilder.CreateTable(
                name: "Ticket",
                columns: table => new
                {
                    codigo_ticket = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ticket = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    fecha_registro = table.Column<DateTime>(type: "datetime", nullable: true),
                    estado_ticket = table.Column<bool>(type: "bit", nullable: false),
                    id_congreso = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ticket__4FFCECF7ADDF3AA2", x => x.codigo_ticket);
                    table.ForeignKey(
                        name: "FK_Ticket_Congreso",
                        column: x => x.id_congreso,
                        principalTable: "Congreso",
                        principalColumn: "id_congreso");
                });

            migrationBuilder.CreateTable(
                name: "Pensum",
                columns: table => new
                {
                    id_pensum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_carrera = table.Column<int>(type: "int", nullable: false),
                    id_semestre = table.Column<int>(type: "int", nullable: false),
                    id_jornada = table.Column<int>(type: "int", nullable: false),
                    nombre_pensum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    estado_pensum = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Pensum__440A696449BE9867", x => x.id_pensum);
                    table.ForeignKey(
                        name: "FK__Pensum__id_carre__656C112C",
                        column: x => x.id_carrera,
                        principalTable: "Carrera",
                        principalColumn: "id_carrera");
                    table.ForeignKey(
                        name: "FK__Pensum__id_jorna__66603565",
                        column: x => x.id_jornada,
                        principalTable: "Jornada",
                        principalColumn: "id_jornada");
                    table.ForeignKey(
                        name: "FK__Pensum__id_semes__6754599E",
                        column: x => x.id_semestre,
                        principalTable: "Semestre",
                        principalColumn: "id_semestre");
                });

            migrationBuilder.CreateTable(
                name: "ExposicionCarrera",
                columns: table => new
                {
                    codigo_expo_carrera = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_exposicion = table.Column<int>(type: "int", nullable: false),
                    id_carrera = table.Column<int>(type: "int", nullable: false),
                    estado_expo_carrera = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Exposici__71AAF154994FF7B6", x => x.codigo_expo_carrera);
                    table.ForeignKey(
                        name: "FK__Exposicio__codig__6383C8BA",
                        column: x => x.codigo_exposicion,
                        principalTable: "Exposicion",
                        principalColumn: "codigo_exposicion");
                    table.ForeignKey(
                        name: "FK__Exposicio__id_ca__6477ECF3",
                        column: x => x.id_carrera,
                        principalTable: "Carrera",
                        principalColumn: "id_carrera");
                });

            migrationBuilder.CreateTable(
                name: "Persona",
                columns: table => new
                {
                    codigo_persona = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_rol = table.Column<int>(type: "int", nullable: false),
                    codigo_ticket = table.Column<int>(type: "int", nullable: false),
                    id_carrera = table.Column<int>(type: "int", nullable: true),
                    carne_persona = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    nombres_persona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    apellidos_persona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    usuario_persona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    password_persona = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    correo_persona = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    estado_persona = table.Column<bool>(type: "bit", nullable: false),
                    id_jornada = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Persona__CD2887CA34D1FC84", x => x.codigo_persona);
                    table.ForeignKey(
                        name: "FK_Persona_Jornada",
                        column: x => x.id_jornada,
                        principalTable: "Jornada",
                        principalColumn: "id_jornada");
                    table.ForeignKey(
                        name: "FK__Persona__codigo___68487DD7",
                        column: x => x.codigo_ticket,
                        principalTable: "Ticket",
                        principalColumn: "codigo_ticket");
                    table.ForeignKey(
                        name: "FK__Persona__id_carr__693CA210",
                        column: x => x.id_carrera,
                        principalTable: "Carrera",
                        principalColumn: "id_carrera");
                    table.ForeignKey(
                        name: "FK__Persona__id_rol__6A30C649",
                        column: x => x.id_rol,
                        principalTable: "Rol",
                        principalColumn: "id_rol");
                });

            migrationBuilder.CreateTable(
                name: "Detalle_Pensum",
                columns: table => new
                {
                    id_detalle_pensum = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    id_curso = table.Column<int>(type: "int", nullable: false),
                    id_pensum = table.Column<int>(type: "int", nullable: false),
                    estado_detalle_pensum = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Detalle___C809F1EF5141B785", x => x.id_detalle_pensum);
                    table.ForeignKey(
                        name: "FK__Detalle_P__id_cu__5FB337D6",
                        column: x => x.id_curso,
                        principalTable: "Curso",
                        principalColumn: "id_curso");
                    table.ForeignKey(
                        name: "FK__Detalle_P__id_pe__60A75C0F",
                        column: x => x.id_pensum,
                        principalTable: "Pensum",
                        principalColumn: "id_pensum");
                });

            migrationBuilder.CreateTable(
                name: "Asistencia",
                columns: table => new
                {
                    codigo_asistencia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_persona = table.Column<int>(type: "int", nullable: false),
                    codigo_expo_carrera = table.Column<int>(type: "int", nullable: false),
                    fecha_asistencia = table.Column<DateTime>(type: "datetime", nullable: true),
                    estado_asistencia = table.Column<bool>(type: "bit", nullable: false),
                    comentario = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    calificacion = table.Column<int>(type: "int", nullable: true),
                    fecha_comentario = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Asistenc__8AAAAF06C5969800", x => x.codigo_asistencia);
                    table.ForeignKey(
                        name: "FK__Asistenci__codig__1AD3FDA4",
                        column: x => x.codigo_persona,
                        principalTable: "Persona",
                        principalColumn: "codigo_persona");
                    table.ForeignKey(
                        name: "FK__Asistenci__codig__1BC821DD",
                        column: x => x.codigo_expo_carrera,
                        principalTable: "ExposicionCarrera",
                        principalColumn: "codigo_expo_carrera");
                });

            migrationBuilder.CreateTable(
                name: "Asignacion_Curso",
                columns: table => new
                {
                    id_asignacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    codigo_persona = table.Column<int>(type: "int", nullable: false),
                    id_detalle_pensum = table.Column<int>(type: "int", nullable: false),
                    id_ciclo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Asignaci__C3F7F96686E8F375", x => x.id_asignacion);
                    table.ForeignKey(
                        name: "FK__Asignacio__codig__5812160E",
                        column: x => x.codigo_persona,
                        principalTable: "Persona",
                        principalColumn: "codigo_persona");
                    table.ForeignKey(
                        name: "FK__Asignacio__id_ci__59063A47",
                        column: x => x.id_ciclo,
                        principalTable: "Ciclo",
                        principalColumn: "id_ciclo");
                    table.ForeignKey(
                        name: "FK__Asignacio__id_de__59FA5E80",
                        column: x => x.id_detalle_pensum,
                        principalTable: "Detalle_Pensum",
                        principalColumn: "id_detalle_pensum");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asignacion_Curso_codigo_persona",
                table: "Asignacion_Curso",
                column: "codigo_persona");

            migrationBuilder.CreateIndex(
                name: "IX_Asignacion_Curso_id_ciclo",
                table: "Asignacion_Curso",
                column: "id_ciclo");

            migrationBuilder.CreateIndex(
                name: "IX_Asignacion_Curso_id_detalle_pensum",
                table: "Asignacion_Curso",
                column: "id_detalle_pensum");

            migrationBuilder.CreateIndex(
                name: "IX_Asistencia_codigo_expo_carrera",
                table: "Asistencia",
                column: "codigo_expo_carrera");

            migrationBuilder.CreateIndex(
                name: "IX_Asistencia_codigo_persona",
                table: "Asistencia",
                column: "codigo_persona");

            migrationBuilder.CreateIndex(
                name: "IX_Carrera_id_facultad",
                table: "Carrera",
                column: "id_facultad");

            migrationBuilder.CreateIndex(
                name: "IX_Congresista_codigo_abreviatura",
                table: "Congresista",
                column: "codigo_abreviatura");

            migrationBuilder.CreateIndex(
                name: "IX_Congreso_id_ciclo",
                table: "Congreso",
                column: "id_ciclo");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Pensum_id_curso",
                table: "Detalle_Pensum",
                column: "id_curso");

            migrationBuilder.CreateIndex(
                name: "IX_Detalle_Pensum_id_pensum",
                table: "Detalle_Pensum",
                column: "id_pensum");

            migrationBuilder.CreateIndex(
                name: "IX_Exposicion_codigo_congresista",
                table: "Exposicion",
                column: "codigo_congresista");

            migrationBuilder.CreateIndex(
                name: "IX_Exposicion_id_congreso",
                table: "Exposicion",
                column: "id_congreso");

            migrationBuilder.CreateIndex(
                name: "IX_ExposicionCarrera_codigo_exposicion",
                table: "ExposicionCarrera",
                column: "codigo_exposicion");

            migrationBuilder.CreateIndex(
                name: "IX_ExposicionCarrera_id_carrera",
                table: "ExposicionCarrera",
                column: "id_carrera");

            migrationBuilder.CreateIndex(
                name: "IX_Pensum_id_carrera",
                table: "Pensum",
                column: "id_carrera");

            migrationBuilder.CreateIndex(
                name: "IX_Pensum_id_jornada",
                table: "Pensum",
                column: "id_jornada");

            migrationBuilder.CreateIndex(
                name: "IX_Pensum_id_semestre",
                table: "Pensum",
                column: "id_semestre");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_codigo_ticket",
                table: "Persona",
                column: "codigo_ticket");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_id_carrera",
                table: "Persona",
                column: "id_carrera");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_id_jornada",
                table: "Persona",
                column: "id_jornada");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_id_rol",
                table: "Persona",
                column: "id_rol");

            migrationBuilder.CreateIndex(
                name: "IX_Ticket_id_congreso",
                table: "Ticket",
                column: "id_congreso");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Asignacion_Curso");

            migrationBuilder.DropTable(
                name: "Asistencia");

            migrationBuilder.DropTable(
                name: "Detalle_Pensum");

            migrationBuilder.DropTable(
                name: "Persona");

            migrationBuilder.DropTable(
                name: "ExposicionCarrera");

            migrationBuilder.DropTable(
                name: "Curso");

            migrationBuilder.DropTable(
                name: "Pensum");

            migrationBuilder.DropTable(
                name: "Ticket");

            migrationBuilder.DropTable(
                name: "Rol");

            migrationBuilder.DropTable(
                name: "Exposicion");

            migrationBuilder.DropTable(
                name: "Carrera");

            migrationBuilder.DropTable(
                name: "Jornada");

            migrationBuilder.DropTable(
                name: "Semestre");

            migrationBuilder.DropTable(
                name: "Congresista");

            migrationBuilder.DropTable(
                name: "Congreso");

            migrationBuilder.DropTable(
                name: "Facultad");

            migrationBuilder.DropTable(
                name: "Abreviatura");

            migrationBuilder.DropTable(
                name: "Ciclo");
        }
    }
}
