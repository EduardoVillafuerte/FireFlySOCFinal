namespace FireFlySOC.Models.Catalogs
{
    public static class IsoControlsCatalog
    {
        public static readonly Dictionary<string, List<(string Codigo, string Nombre)>> Controles = new()
        {
            ["A.5 — Controles organizacionales"] = new()
            {
                ("A.5.1", "Políticas de seguridad de la información"),
                ("A.5.2", "Roles y responsabilidades de seguridad de la información"),
                ("A.5.3", "Segregación de funciones"),
                ("A.5.4", "Responsabilidades de la dirección"),
                ("A.5.5", "Contacto con autoridades"),
                ("A.5.6", "Contacto con grupos de interés especial"),
                ("A.5.7", "Inteligencia de amenazas"),
                ("A.5.8", "Seguridad de la información en la gestión de proyectos"),
                ("A.5.9", "Inventario de información y otros activos asociados"),
                ("A.5.10", "Uso aceptable de la información y otros activos asociados"),
                ("A.5.11", "Devolución de activos"),
                ("A.5.12", "Clasificación de la información"),
                ("A.5.13", "Etiquetado de la información"),
                ("A.5.14", "Transferencia de información"),
                ("A.5.15", "Control de acceso"),
                ("A.5.16", "Gestión de identidades"),
                ("A.5.17", "Información de autenticación"),
                ("A.5.18", "Derechos de acceso"),
                ("A.5.19", "Seguridad de la información en las relaciones con proveedores"),
                ("A.5.20", "Tratamiento de la seguridad de la información en acuerdos con proveedores"),
                ("A.5.21", "Gestión de la seguridad de la información en la cadena de suministro TIC"),
                ("A.5.22", "Seguimiento, revisión y gestión de cambios de servicios de proveedores"),
                ("A.5.23", "Seguridad de la información para el uso de servicios en la nube"),
                ("A.5.24", "Planificación y preparación de la gestión de incidentes de seguridad"),
                ("A.5.25", "Evaluación y decisión sobre eventos de seguridad de la información"),
                ("A.5.26", "Respuesta a incidentes de seguridad de la información"),
                ("A.5.27", "Aprendizaje de los incidentes de seguridad de la información"),
                ("A.5.28", "Recopilación de evidencias"),
                ("A.5.29", "Seguridad de la información durante la interrupción"),
                ("A.5.30", "Preparación de las TIC para la continuidad del negocio"),
                ("A.5.31", "Requisitos legales, estatutarios, reglamentarios y contractuales"),
                ("A.5.32", "Derechos de propiedad intelectual"),
                ("A.5.33", "Protección de los registros"),
                ("A.5.34", "Privacidad y protección de datos personales (PII)"),
                ("A.5.35", "Revisión independiente de la seguridad de la información"),
                ("A.5.36", "Cumplimiento de políticas, normas y estándares de seguridad"),
                ("A.5.37", "Procedimientos operativos documentados")
            },
            ["A.6 — Controles de personas"] = new()
            {
                ("A.6.1", "Investigación de antecedentes"),
                ("A.6.2", "Términos y condiciones del empleo"),
                ("A.6.3", "Concienciación, educación y formación en seguridad de la información"),
                ("A.6.4", "Proceso disciplinario"),
                ("A.6.5", "Responsabilidades tras la finalización o cambio de empleo"),
                ("A.6.6", "Acuerdos de confidencialidad o no divulgación"),
                ("A.6.7", "Trabajo remoto"),
                ("A.6.8", "Reporte de eventos de seguridad de la información")
            },
            ["A.7 — Controles físicos"] = new()
            {
                ("A.7.1", "Perímetros de seguridad física"),
                ("A.7.2", "Controles físicos de entrada"),
                ("A.7.3", "Seguridad de oficinas, despachos e instalaciones"),
                ("A.7.4", "Monitoreo de seguridad física"),
                ("A.7.5", "Protección contra amenazas físicas y ambientales"),
                ("A.7.6", "Trabajo en áreas seguras"),
                ("A.7.7", "Escritorio y pantalla despejados"),
                ("A.7.8", "Emplazamiento y protección de equipos"),
                ("A.7.9", "Seguridad de los activos fuera de las instalaciones"),
                ("A.7.10", "Soportes de almacenamiento"),
                ("A.7.11", "Servicios de suministro"),
                ("A.7.12", "Seguridad del cableado"),
                ("A.7.13", "Mantenimiento de equipos"),
                ("A.7.14", "Eliminación o reutilización segura de equipos")
            },
            ["A.8 — Controles tecnológicos"] = new()
            {
                ("A.8.1", "Dispositivos de usuario final"),
                ("A.8.2", "Derechos de acceso privilegiado"),
                ("A.8.3", "Restricción de acceso a la información"),
                ("A.8.4", "Acceso al código fuente"),
                ("A.8.5", "Autenticación segura"),
                ("A.8.6", "Gestión de capacidad"),
                ("A.8.7", "Protección contra malware"),
                ("A.8.8", "Gestión de vulnerabilidades técnicas"),
                ("A.8.9", "Gestión de la configuración"),
                ("A.8.10", "Eliminación de información"),
                ("A.8.11", "Enmascaramiento de datos"),
                ("A.8.12", "Prevención de fuga de datos"),
                ("A.8.13", "Copias de seguridad de la información"),
                ("A.8.14", "Redundancia de instalaciones de procesamiento"),
                ("A.8.15", "Registro de eventos (logging)"),
                ("A.8.16", "Actividades de monitoreo"),
                ("A.8.17", "Sincronización de reloj"),
                ("A.8.18", "Uso de programas utilitarios privilegiados"),
                ("A.8.19", "Instalación de software en sistemas operativos"),
                ("A.8.20", "Seguridad de las redes"),
                ("A.8.21", "Seguridad de los servicios de red"),
                ("A.8.22", "Segregación de redes"),
                ("A.8.23", "Filtrado web"),
                ("A.8.24", "Uso de criptografía"),
                ("A.8.25", "Ciclo de vida de desarrollo seguro"),
                ("A.8.26", "Requisitos de seguridad de aplicaciones"),
                ("A.8.27", "Arquitectura de sistemas segura e ingeniería de principios"),
                ("A.8.28", "Codificación segura"),
                ("A.8.29", "Pruebas de seguridad en desarrollo y aceptación"),
                ("A.8.30", "Desarrollo externalizado"),
                ("A.8.31", "Separación de entornos de desarrollo, prueba y producción"),
                ("A.8.32", "Gestión de cambios"),
                ("A.8.33", "Información de prueba"),
                ("A.8.34", "Protección de sistemas de información durante pruebas de auditoría")
            }
        };
    }
}
