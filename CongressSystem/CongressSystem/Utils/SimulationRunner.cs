using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using CongressSystem.Models;
using CongressSystem.Services;
using CongressSystem.Utils;

namespace CongressSystem.Utils
{
    public static class SimulationRunner
    {
        public static async Task RunAsync(CongressSystemContext db, EmailService emailService, IWebHostEnvironment env)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("INICIANDO SIMULACIÓN DE REGISTRO DE ESTUDIANTES");
            Console.WriteLine("==================================================");

            var congreso = await db.Congresos
                .Where(c => c.EstadoCongreso)
                .OrderByDescending(c => c.FechaInicio)
                .FirstOrDefaultAsync();

            if (congreso == null)
            {
                Console.WriteLine("ERROR: No se encontró ningún congreso activo.");
                return;
            }

            int idCongreso = congreso.IdCongreso;
            Console.WriteLine($"Congreso activo: {congreso.TituloCongreso} (ID: {idCongreso})");

            // 1. Generar 2 tickets
            Console.WriteLine("\n--- Generando 2 tickets ---");
            var ticketEco = new Ticket
            {
                IdCongreso = idCongreso,
                EstadoTicket = false,
                Ticket1 = TicketUtil.GenerateTicketNumber(idCongreso)
            };
            var ticketIng = new Ticket
            {
                IdCongreso = idCongreso,
                EstadoTicket = false,
                Ticket1 = TicketUtil.GenerateTicketNumber(idCongreso)
            };

            db.Tickets.Add(ticketEco);
            db.Tickets.Add(ticketIng);
            await db.SaveChangesAsync();

            ticketEco.Ticket1 = ticketEco.Ticket1 + $"{ticketEco.CodigoTicket:D3}";
            ticketIng.Ticket1 = ticketIng.Ticket1 + $"{ticketIng.CodigoTicket:D3}";
            db.Tickets.Update(ticketEco);
            db.Tickets.Update(ticketIng);
            await db.SaveChangesAsync();

            Console.WriteLine($"Ticket 1 (Económicas): {ticketEco.Ticket1} [CodigoTicket: {ticketEco.CodigoTicket}]");
            Console.WriteLine($"Ticket 2 (Ingeniería): {ticketIng.Ticket1} [CodigoTicket: {ticketIng.CodigoTicket}]");

            // 2. Registro Estudiante 1 - Ciencias Económicas
            Console.WriteLine("\n--- Registrando Estudiante 1: Ciencias Económicas ---");
            await RegisterStudentAsync(
                db, emailService, env,
                ticket: ticketEco,
                nombres: "Alan Styb",
                apellidos: "Batz Gómez",
                carne: "2026001001",
                correo: "alanstyb@gmail.com",
                idFacultad: 2,
                idCarrera: 5, // Licenciatura en Administración de Empresas
                idJornada: 1
            );

            // 3. Registro Estudiante 2 - Ingeniería
            Console.WriteLine("\n--- Registrando Estudiante 2: Ingeniería ---");
            await RegisterStudentAsync(
                db, emailService, env,
                ticket: ticketIng,
                nombres: "Alan",
                apellidos: "Batz",
                carne: "2026001002",
                correo: "alanbatz16@gmail.com",
                idFacultad: 1,
                idCarrera: 1, // Ingeniería en Sistemas
                idJornada: 1
            );

            Console.WriteLine("\n==================================================");
            Console.WriteLine("SIMULACIÓN COMPLETADA EXITOSAMENTE");
            Console.WriteLine("==================================================");
        }

        private static async Task RegisterStudentAsync(
            CongressSystemContext db, EmailService emailService, IWebHostEnvironment env,
            Ticket ticket, string nombres, string apellidos, string carne, string correo,
            int idFacultad, int idCarrera, int idJornada)
        {
            string password = PasswordUtil.generateRandomPassword();
            string passwordHash = PasswordUtil.ConvertSHA3_512(password);

            var persona = new Persona
            {
                CarnePersona = carne,
                CorreoPersona = correo,
                NombresPersona = nombres,
                ApellidosPersona = apellidos,
                IdCarrera = idCarrera,
                IdJornada = idJornada,
                IdRol = 4, // Rol de estudiante / congresista
                CodigoTicket = ticket.CodigoTicket,
                UsuarioPersona = ticket.Ticket1,
                PasswordPersona = passwordHash,
                EstadoPersona = true
            };

            ticket.EstadoTicket = true;
            ticket.FechaRegistro = DateTime.Now;

            db.Personas.Add(persona);
            await db.SaveChangesAsync();

            Console.WriteLine($"Estudiante registrado: {nombres} {apellidos}");
            Console.WriteLine($"Usuario / Ticket: {persona.UsuarioPersona}");
            Console.WriteLine($"Contraseña: {password}");
            Console.WriteLine($"Correo destino: {correo}");

            // Selección de plantilla según facultad
            string templateFileName = "Credentials_Template.html";
            string emailSubject = "Credenciales de acceso";
            Dictionary<string, string>? linkedResources = null;
            string imagesDir = Path.Combine(env.WebRootPath, "EmailTemplates", "images");

            if (idFacultad == 2) // Ciencias Económicas
            {
                templateFileName = "Credentials_Template_Economicas.html";
                emailSubject = "Credenciales de acceso - Ciencias Económicas";
                linkedResources = new Dictionary<string, string>
                {
                    { "header_img", Path.Combine(imagesDir, "economicas_header.png") },
                    { "footer_img", Path.Combine(imagesDir, "economicas_footer.png") }
                };
            }
            else if (idFacultad == 1) // Ingeniería
            {
                templateFileName = "Credentials_Template_Ingenieria.html";
                emailSubject = "Credenciales de acceso - Ingeniería";
                linkedResources = new Dictionary<string, string>
                {
                    { "header_img", Path.Combine(imagesDir, "ingenieria_header.png") },
                    { "footer_img", Path.Combine(imagesDir, "ingenieria_footer.png") }
                };
            }

            string path = Path.Combine(env.WebRootPath, "EmailTemplates", templateFileName);
            if (!File.Exists(path))
            {
                Console.WriteLine($"ADVERTENCIA: No se encontró plantilla en {path}, usando fallback.");
                path = Path.Combine(env.WebRootPath, "EmailTemplates", "Credentials_Template.html");
                linkedResources = null;
            }

            string content = File.ReadAllText(path);
            string htmlBody = string.Format(content,
                persona.NombresPersona,
                persona.ApellidosPersona,
                persona.UsuarioPersona,
                password);

            var emailDTO = new EmailDTO
            {
                To = persona.CorreoPersona,
                Subject = emailSubject,
                Body = htmlBody,
                LinkedResources = linkedResources
            };

            Console.WriteLine($"Enviando correo con plantilla: {templateFileName}...");
            bool sent = emailService.Enviar(emailDTO);
            Console.WriteLine($"Resultado de envío a {correo}: {(sent ? "EXITOSO (Correo enviado correctamente)" : "FALLIDO")}");
        }

        public static async Task RunCatedraticoAsync(
            CongressSystemContext db, EmailService emailService, IWebHostEnvironment env, string correo)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("INICIANDO SIMULACIÓN DE REGISTRO DE CATEDRÁTICO");
            Console.WriteLine("==================================================");

            var congreso = await db.Congresos
                .Where(c => c.EstadoCongreso)
                .OrderByDescending(c => c.FechaInicio)
                .FirstOrDefaultAsync();

            if (congreso == null)
            {
                Console.WriteLine("ERROR: No se encontró ningún congreso activo.");
                return;
            }

            int idCongreso = congreso.IdCongreso;
            var ticketCat = new Ticket
            {
                IdCongreso = idCongreso,
                EstadoTicket = false,
                Ticket1 = TicketUtil.GenerateTicketNumber(idCongreso)
            };
            db.Tickets.Add(ticketCat);
            await db.SaveChangesAsync();

            ticketCat.Ticket1 = ticketCat.Ticket1 + $"{ticketCat.CodigoTicket:D3}";
            db.Tickets.Update(ticketCat);
            await db.SaveChangesAsync();

            Console.WriteLine($"Ticket Catedrático: {ticketCat.Ticket1} [CodigoTicket: {ticketCat.CodigoTicket}]");

            string password = PasswordUtil.generateRandomPassword();
            string passwordHash = PasswordUtil.ConvertSHA3_512(password);

            var persona = new Persona
            {
                CorreoPersona = correo,
                NombresPersona = "Profesor",
                ApellidosPersona = "Invitado",
                IdRol = 3, // Catedrático
                CodigoTicket = ticketCat.CodigoTicket,
                UsuarioPersona = ticketCat.Ticket1,
                PasswordPersona = passwordHash,
                EstadoPersona = true
            };

            ticketCat.EstadoTicket = true;
            ticketCat.FechaRegistro = DateTime.Now;

            db.Personas.Add(persona);
            await db.SaveChangesAsync();

            string imagesDir = Path.Combine(env.WebRootPath, "EmailTemplates", "images");
            string templateFileName = "Credentials_Template_Catedraticos.html";
            var linkedResources = new Dictionary<string, string>
            {
                { "header_img", Path.Combine(imagesDir, "profesores_header.png") },
                { "footer_img", Path.Combine(imagesDir, "profesores_footer.png") }
            };

            string path = Path.Combine(env.WebRootPath, "EmailTemplates", templateFileName);
            string content = File.ReadAllText(path);
            string htmlBody = string.Format(content,
                persona.NombresPersona,
                persona.ApellidosPersona,
                persona.UsuarioPersona,
                password);

            var emailDTO = new EmailDTO
            {
                To = persona.CorreoPersona,
                Subject = "Credenciales de acceso - Catedrático",
                Body = htmlBody,
                LinkedResources = linkedResources
            };

            Console.WriteLine($"Enviando correo de catedrático con plantilla {templateFileName} a {correo}...");
            bool sent = emailService.Enviar(emailDTO);
            Console.WriteLine($"Resultado de envío a {correo}: {(sent ? "EXITOSO (Correo enviado correctamente)" : "FALLIDO")}");
        }
    }
}
