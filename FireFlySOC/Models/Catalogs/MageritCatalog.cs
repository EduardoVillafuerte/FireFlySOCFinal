namespace FireFlySOC.Models.Catalogs
{
    public static class MageritCatalog
    {
        public static readonly Dictionary<string, List<(string Codigo, string Nombre, int ProbabilidadBase)>> Amenazas = new()
        {
            ["[N] Desastres naturales"] = new()
            {
                ("N.1", "Fuego (incendio)", 1),
                ("N.2", "Daños por agua (inundación)", 1),
                ("N.*", "Desastres naturales (terremoto, tormenta, etc.)", 1)
            },
            ["[I] De origen industrial"] = new()
            {
                ("I.1", "Fuego", 1),
                ("I.2", "Daños por agua", 2),
                ("I.3", "Contaminación mecánica (vibraciones, polvo, suciedad)", 2),
                ("I.4", "Contaminación electromagnética", 2),
                ("I.5", "Avería de origen físico o lógico", 3),
                ("I.6", "Corte del suministro eléctrico", 3),
                ("I.7", "Condiciones inadecuadas de temperatura o humedad", 2),
                ("I.8", "Fallo de servicios de comunicaciones", 3),
                ("I.9", "Interrupción de otros servicios o suministros esenciales", 2),
                ("I.10", "Degradación de los soportes de almacenamiento", 2),
                ("I.11", "Emanaciones electromagnéticas", 1)
            },
            ["[E] Errores y fallos no intencionados"] = new()
            {
                ("E.1", "Errores de los usuarios", 4),
                ("E.2", "Errores del administrador", 3),
                ("E.3", "Errores de monitorización (log)", 3),
                ("E.4", "Errores de configuración", 4),
                ("E.7", "Deficiencias en la organización", 3),
                ("E.8", "Difusión de software dañino (no intencionada)", 3),
                ("E.9", "Errores de [re-]encaminamiento", 2),
                ("E.10", "Errores de secuencia", 2),
                ("E.14", "Escapes de información", 3),
                ("E.15", "Alteración accidental de la información", 3),
                ("E.18", "Destrucción de información", 2),
                ("E.19", "Fugas de información", 3),
                ("E.20", "Vulnerabilidades de los programas (software)", 4),
                ("E.21", "Errores de mantenimiento / actualización de software", 3),
                ("E.23", "Errores de mantenimiento / actualización de hardware", 2),
                ("E.24", "Caída del sistema por agotamiento de recursos", 3),
                ("E.25", "Pérdida de equipos", 2),
                ("E.28", "Indisponibilidad del personal", 2)
            },
            ["[A] Ataques intencionados"] = new()
            {
                ("A.3", "Manipulación de los registros de actividad (log)", 3),
                ("A.4", "Manipulación de la configuración", 3),
                ("A.5", "Suplantación de la identidad del usuario", 4),
                ("A.6", "Abuso de privilegios de acceso", 4),
                ("A.7", "Uso no previsto", 3),
                ("A.8", "Difusión de software dañino (malware / ransomware)", 5),
                ("A.9", "[Re-]encaminamiento de mensajes", 2),
                ("A.10", "Alteración de secuencia", 2),
                ("A.11", "Acceso no autorizado", 5),
                ("A.12", "Análisis de tráfico", 3),
                ("A.13", "Repudio", 2),
                ("A.14", "Interceptación de información (escucha)", 3),
                ("A.15", "Modificación deliberada de la información", 3),
                ("A.18", "Destrucción de información", 3),
                ("A.19", "Divulgación de información", 3),
                ("A.22", "Manipulación de programas", 3),
                ("A.23", "Manipulación de los equipos", 2),
                ("A.24", "Denegación de servicio", 4),
                ("A.25", "Robo", 3),
                ("A.26", "Ataque destructivo", 2),
                ("A.28", "Indisponibilidad del personal (intencionada)", 2),
                ("A.29", "Extorsión", 3),
                ("A.30", "Ingeniería social", 5)
            }
        };
    }
}
