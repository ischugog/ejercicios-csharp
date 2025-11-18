# Cómo configurar C# en Visual Studio Code (Windows) – Noviembre 2025
## (Lo que hice paso a paso y FUNCIONÓ al 100%)

### 1. Descargar e instalar el SDK de .NET
- Fui a https://dotnet.microsoft.com/download
- Descargué el instalador: **dotnet-sdk-10.0.100-win-x64.exe**
- Lo ejecuté → doble clic → Install → esperar 1–2 minutos → listo.

Comprobar que está bien instalado (en CMD o PowerShell):
```bash
dotnet --version

→ Debe decir 10.0.100 (o superior)
2. Instalar Visual Studio Code

Fui a https://code.visualstudio.com/
Descargué el instalador de Windows → doble clic → Next, Next, Finish.

3. Instalar la extensión oficial de C# en VS Code

Abrí VS Code
Fui a Extensiones (Ctrl+Shift+X)
Busqué: C# Dev Kit (publicado por Microsoft)
Hice clic en Install (incluye todo: C#, IntelliSense, depurador, etc.)

4. Crear mi primer proyecto de consola
En la terminal (CMD, PowerShell o Terminal de Windows) escribí:
Bashdotnet new console -n HolaMundo
cd HolaMundo
code .
→ Esto crea el proyecto y abre VS Code directamente en la carpeta correcta.
5. Ejecutar el programa
Dentro de VS Code:

Menú → Terminal → Nuevo terminal
Escribí:

Bashdotnet run
→ Aparece en pantalla: Hello, World!
¡Y YA ESTÁ! Tengo C# 100% funcional en VS Code.
Comandos rápidos que siempre voy a usar de ahora en adelante
Bash# Crear nuevo proyecto consola
dotnet new console -n NombreDelProyecto
cd NombreDelProyecto
code .

# Ejecutar cualquier proyecto
dotnet run
Bonus (para la próxima vez, más rápido aún)
Desde cualquier carpeta puedo escribir directamente:
Bashdotnet new console -n MiNuevoPrograma && cd MiNuevoPrograma && code .
y en un solo Enter tengo todo listo.
