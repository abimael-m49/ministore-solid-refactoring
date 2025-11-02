# MiniStore - Refactorización con Principios SOLID

##  Información del Proyecto

**Universidad:** Universidad San Pablo de Guatemala  
**Curso:** Programación II  
**Docente:** Ing. Jonatan Sandoval  
**Tema:** Diseño de Software y Principios SOLID

###  Integrante

- Alan Abimael Matzir Agustín 2500363

---

##  Objetivo

Refactorizar un sistema de tienda (MiniStore) aplicando los cinco principios SOLID para crear una arquitectura limpia y mantenible.

## Arquitectura

```
MiniStoreRefactored/
├── Domain/              # Entidades e Interfaces
├── Application/         # Servicios y Lógica de Negocio
├── Infrastructure/      # Implementaciones Concretas
└── Presentation/        # Interfaz de Usuario
```

##  Principios SOLID Aplicados

### S - Single Responsibility Principle
Cada clase tiene una sola responsabilidad.

### O - Open/Closed Principle
Patrón Strategy para extensión sin modificación.

### L - Liskov Substitution Principle
Todas las implementaciones son intercambiables.

### I - Interface Segregation Principle
Interfaces pequeñas y específicas.

### D - Dependency Inversion Principle
Inyección de dependencias con interfaces.

##  Cómo Ejecutar

```bash
dotnet restore
dotnet build
dotnet run
```

##  Mejoras

| Métrica | Antes | Después |
|---------|-------|---------|
| Clases | 1 monolítica | 15+ especializadas |
| Líneas/clase | 150+ | 30-40 |
| Testabilidad | Imposible | Fácil |

---

**Fecha:** Octubre 2025
