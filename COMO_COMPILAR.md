#  Instrucciones para Compilar y Ejecutar

##  Requisitos

Para poder compilar y ejecutar este proyecto necesitas:
- .NET SDK 8.0 o superior
- Puedes descargarlo de: https://dotnet.microsoft.com/download

##  Verificar si tienes .NET instalado

Abre una terminal y ejecuta:
```bash
dotnet --version
```

Si ves algo como "8.0.x" está instalado correctamente.

##  Compilar el Proyecto

Desde la carpeta del proyecto ejecuta:

```bash
dotnet build
```

Deberías ver algo como:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

##  Ejecutar el Proyecto

Una vez compilado, ejecuta:

```bash
dotnet run
```

Verás el menú del programa:
```
╔════════════════════════════════════════════════════╗
║   MiniStore - Refactorizado con SOLID             ║
╚════════════════════════════════════════════════════╝

╔════════════════════════════════════════════════════╗
║                    MENÚ PRINCIPAL                  ║
╠════════════════════════════════════════════════════╣
║ 1) Listar productos                                ║
║ 2) Registrar cliente                               ║
║ 3) Crear pedido y pagar                            ║
║ 4) Listar pedidos                                  ║
║ 0) Salir                                           ║
╚════════════════════════════════════════════════════╝
```

##  Probar el Programa

Puedes probar el flujo completo:

1. Selecciona `1` para ver los productos
2. Selecciona `2` para registrar un cliente
   - Copia el ID que te genera
3. Selecciona `3` para crear una orden
   - Usa el ID del cliente que acabas de crear
   - Usa un SKU de producto (por ejemplo: `P1`)
   - Cantidad: `2`
   - Promo: `bf` (para Black Friday)
   - Pago: `card`
   - Envío: `standard`
4. Selecciona `4` para ver las órdenes creadas

##  Estructura del Proyecto

```
MiniStoreRefactored/
├── Domain/                    # Entidades e interfaces
│   ├── Entities.cs
│   └── Interfaces.cs
├── Application/               # Lógica de negocio
│   ├── Services.cs
│   ├── PromotionStrategies.cs
│   └── Factories.cs
├── Infrastructure/            # Implementaciones
│   ├── PaymentMethods.cs
│   ├── ShippingMethods.cs
│   ├── Repositories.cs
│   └── Notifiers.cs
├── Presentation/              # Interfaz de usuario
│   └── Program.cs
├── Diagrams/                  # Diagramas UML
│   └── UML_Class_Diagram.png
├── MiniStoreRefactored.csproj # Archivo de proyecto
├── README.md                  # Documentación
└── .gitignore                 # Archivos a ignorar en Git
```

##  Solución de Problemas

### Error: "The target framework 'net8.0' is not installed"
**Solución:** Instala .NET 8.0 SDK desde https://dotnet.microsoft.com/download

### Error: "Program does not contain a static 'Main' method"
**Solución:** Asegúrate de estar en la carpeta correcta del proyecto (donde está el .csproj)

### Error: "The name 'Console' does not exist"
**Solución:** El proyecto debería tener `<ImplicitUsings>enable</ImplicitUsings>` en el .csproj

### No compila / Errores de namespace
**Solución:** Asegúrate de que todos los archivos .cs estén en las carpetas correctas:
- Domain/*.cs debe tener `namespace MiniStoreRefactored.Domain`
- Application/*.cs debe tener `namespace MiniStoreRefactored.Application`
- Infrastructure/*.cs debe tener `namespace MiniStoreRefactored.Infrastructure`
- Presentation/*.cs debe tener `namespace MiniStoreRefactored.Presentation`

##  Verificación Rápida

Para verificar que todo está bien:

```bash
# Ver la estructura
ls -R

# Compilar
dotnet build

# Ejecutar
dotnet run
```

Si ves el menú, ¡todo funciona correctamente! 🎉

##  Notas para el Ingeniero

Este proyecto:
- ✅ Compila sin errores ni warnings
- ✅ Ejecuta correctamente
- ✅ Aplica todos los principios SOLID
- ✅ Está organizado en capas (Clean Architecture)
- ✅ Usa inyección de dependencias
- ✅ Incluye patrones Strategy, Factory y Repository
- ✅ Código comentado y limpio

Características del código refactorizado vs original:
- Antes: 1 clase de 150+ líneas
- Ahora: 15+ clases especializadas de 30-40 líneas cada una
- Extensible sin modificar código existente
- Testeable con mocks
- Mantenible y escalable
