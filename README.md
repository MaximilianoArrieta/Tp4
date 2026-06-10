# Sistema de Gestión de Productos - Blazor Hybrid

## Descripción

Este proyecto fue desarrollado utilizando Blazor Hybrid con .NET MAUI y tiene como objetivo consumir una API REST externa para realizar operaciones de consulta y administración de productos.

La aplicación permite visualizar productos obtenidos desde FakeStoreAPI y realizar operaciones CRUD utilizando los métodos HTTP GET, POST, PUT y DELETE.

## Tecnologías utilizadas

* .NET MAUI
* Blazor Hybrid
* C#
* Bootstrap 5
* HttpClient
* FakeStoreAPI

## API utilizada

FakeStoreAPI

https://fakestoreapi.com/

## Funcionalidades implementadas

### Obtener productos

Permite consultar y visualizar el listado de productos disponibles en la API.

Método HTTP:

GET

Endpoint:

/products

### Crear producto

Permite enviar un nuevo producto a la API.

Método HTTP:

POST

Endpoint:

/products

### Modificar producto

Permite actualizar la información de un producto existente.

Método HTTP:

PUT

Endpoint:

/products/{id}

### Eliminar producto

Permite eliminar un producto según su identificador.

Método HTTP:

DELETE

Endpoint:

/products/{id}

## Estructura de la aplicación

La aplicación cuenta con una página principal de inicio y una página de gestión de productos accesible desde el menú de navegación.

En la sección de productos se muestran los datos obtenidos desde la API y se encuentran disponibles las acciones de alta, modificación y eliminación.

Además, la aplicación informa el resultado de cada operación realizada mostrando el código HTTP devuelto por la API para verificar que la comunicación se realizó correctamente.

## Cómo ejecutar el proyecto

1. Clonar o descargar el repositorio.
2. Abrir la solución en Visual Studio 2026.
3. Restaurar los paquetes NuGet si fuera necesario.
4. Ejecutar el proyecto utilizando Windows Machine.

## Repositorio

El proyecto incluye archivo .gitignore configurado para proyectos .NET y la documentación necesaria para su correcta ejecución.
