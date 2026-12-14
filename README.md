
# GAMEVAULT

Proyecto final de la Unidad Didáctica 2: aplicación de escritorio para
gestionar una biblioteca personal de videojuegos.

## Descripción
GameVault es una aplicación de escritorio WPF para gestionar
una biblioteca personal de videojuegos.

## Tecnologías
- C#
- WPF
- SQLite

## Base de datos

La aplicación utiliza dos tablas:

### Plataformas
- Id
- Nombre
- Fabricante

### Videojuegos
- Id
- Titulo
- Genero
- Nota
- Completado
- PlataformaId

Relación 1:N:
Una plataforma puede tener muchos videojuegos.

## Funcionalidades
- Crear, modificar y eliminar plataformas.
- Crear, modificar y eliminar videojuegos.
- Listar videojuegos según la plataforma.
- Buscar videojuegos por título.
- Guardar los datos en SQLite.

## Diseño visual
Se utiliza un diseño oscuro inspirado en las
bibliotecas digitales de videojuegos.

Colores principales:
- Fondo azul oscuro.
- Paneles diferenciados.
- Verde para guardar.
- Rojo para eliminar.
- Azul para selección.

## Ejecución
### Requisitos
- Windows.
- SDK de .NET 10.
- Visual Studio 2026 con la carga de trabajo **Desarrollo de escritorio .NET**
  o el SDK de .NET instalado.

### Con Visual Studio
1. Abrir `Proyecto_final_UD2.slnx`.
2. Restaurar los paquetes NuGet.
3. Establecer `Proyecto_final_UD2` como proyecto de inicio.
4. Ejecutar la aplicación.

## Capturas
### Biblioteca principal

Vista principal de GameVault con el listado de plataformas, el listado de
videojuegos, el buscador y el panel de edición.

![Biblioteca principal de GameVault](docs/capturas/biblioteca-principal.png)
![Confirmación eliminar juego/plataforma](docs/capturas/confirmacion-eliminar.png)
