# 🚀 CryptoApp - Plataforma de Criptomonedas

Una aplicación web completa desarrollada en ASP.NET Core para la gestión de criptomonedas con funcionalidades avanzadas de seguridad y autenticación.

## 📋 Características Principales

### 🔐 Autenticación y Seguridad
- ✅ Registro de usuarios con validación de email
- ✅ Sistema de login con bloqueo por intentos fallidos
- ✅ Preguntas de seguridad obligatorias
- ✅ Encriptación de contraseñas con BCrypt
- ✅ Tokens encriptados con AES
- ✅ Validación de documentos KYC

### 💼 Gestión de Usuarios
- ✅ Perfiles de usuario completos
- ✅ Sistema de beneficiarios
- ✅ Carga y validación de documentos
- ✅ Configuración de preguntas de seguridad
- ✅ Cambio de contraseña con verificación

### 🏦 Funcionalidades Crypto
- ✅ Dashboard principal
- ✅ Gestión de activos
- ✅ Sistema de depósitos
- ✅ Sistema de retiros
- ✅ Portafolio de inversiones
- ✅ Resúmenes y reportes

## 🛠️ Tecnologías Utilizadas

### Backend
- **Framework**: ASP.NET Core 8.0
- **Base de Datos**: PostgreSQL
- **ORM**: Entity Framework Core
- **Autenticación**: Cookie Authentication
- **Encriptación**: BCrypt.Net, AES

### Frontend
- **UI Framework**: Bootstrap 5
- **JavaScript**: Vanilla JS
- **Icons**: Bootstrap Icons
- **Responsive Design**: Mobile-first

### Seguridad
- **Hash de Contraseñas**: BCrypt
- **Encriptación de Tokens**: AES-256
- **Validación de Entrada**: Data Annotations
- **Protección CSRF**: Integrada
- **Sesiones Seguras**: HttpOnly Cookies

## 📦 Instalación y Configuración

### Prerrequisitos
- .NET 8.0 SDK
- PostgreSQL 12+
- Git

### 1. Clonar el Repositorio
```bash
git clone https://github.com/tu-usuario/CryptoApp.git
cd CryptoApp
```

### 2. Configurar Base de Datos
```bash
# Crear base de datos en PostgreSQL
createdb cryptoapp

# Actualizar cadena de conexión en appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=cryptoapp;Username=tu_usuario;Password=tu_password"
}
```

### 3. Aplicar Migraciones
```bash
dotnet ef database update
```

### 4. Ejecutar la Aplicación
```bash
dotnet run
```

La aplicación estará disponible en: `https://localhost:5001`

## 🗄️ Estructura de Base de Datos

### Tablas Principales
- **customer** - Información de usuarios
- **customer_questions** - Preguntas de seguridad configuradas
- **customer_qrecovery** - Catálogo de preguntas disponibles
- **customer_ben** - Beneficiarios de usuarios
- **customer_pic** - Documentos e imágenes
- **paises** / **estados** - Datos geográficos

## 🔧 Configuración

### Variables de Entorno
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=cryptoapp;Username=postgres;Password=password"
  },
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Email": "tu-email@gmail.com",
    "Password": "tu-app-password"
  },
  "AppSettings": {
    "MailSoporte": "soporte@tuempresa.com",
    "TelSoporte": "+1-234-567-8900"
  }
}
```

## 🚀 Funcionalidades Destacadas

### Sistema de Autenticación Robusto
- Registro con verificación de email
- Login con bloqueo temporal por intentos fallidos
- Preguntas de seguridad obligatorias
- Recuperación de contraseña segura

### Validación de Documentos KYC
- Carga de documentos (Pasaporte, Licencia, ID)
- Validación automática
- Sistema de aprobación

### Dashboard Interactivo
- Resumen de activos
- Gráficos en tiempo real
- Historial de transacciones
- Gestión de portafolio

## 🔒 Seguridad

### Medidas Implementadas
- ✅ Hash BCrypt para contraseñas
- ✅ Encriptación AES para tokens sensibles
- ✅ Validación de entrada en todos los formularios
- ✅ Protección contra ataques de fuerza bruta
- ✅ Sesiones seguras con expiración
- ✅ Validación de preguntas de seguridad

### Buenas Prácticas
- Principio de menor privilegio
- Validación tanto en cliente como servidor
- Logging de eventos de seguridad
- Manejo seguro de errores

## 📱 Responsive Design

La aplicación está optimizada para:
- 📱 Dispositivos móviles
- 💻 Tablets
- 🖥️ Escritorio
- 📺 Pantallas grandes

## 🤝 Contribución

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## 👨‍💻 Autor

**Tu Nombre**
- GitHub: [@tu-usuario](https://github.com/tu-usuario)
- Email: tu-email@ejemplo.com

## 🙏 Agradecimientos

- ASP.NET Core Team
- Entity Framework Team
- Bootstrap Team
- Comunidad de desarrolladores

---

⭐ ¡No olvides dar una estrella al proyecto si te fue útil!