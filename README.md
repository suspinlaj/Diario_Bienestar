# 📝 **Diario de Bienestar**

Una aplicación de escritorio diseñada para llevar un seguimiento personal del estado de ánimo, la energía y la actividad física. Destaca por su estética cálida y cercana, simulando a la perfección la experiencia de escribir en una libreta de papel cuadriculado real.

## 📘 **Acerca de este proyecto**

Este proyecto fue desarrollado para la asignatura de **Desarrollo de Interfaces** en el segundo año de DAM (DAM 2). El objetivo era crear una aplicación de registro de datos (CRUD) utilizando el framework .NET MAUI, pero llevándolo al siguiente nivel a través de la personalización visual extrema. Cada componente, desde los fondos hasta los controles de entrada de datos, ha sido modificado mediante XAML para mantener una coherencia visual total con la temática de "diario personal".

## 🔧 **Funcionalidades y Características**

- **Diseño Inmersivo (Skeuomorfismo):** La interfaz imita elementos físicos del mundo real, como libretas, notas adhesivas (post-its), clips y papel cuadriculado, usando tipografías personalizadas que simulan la escritura a mano.
- **Registro de Diario Personalizado:** Formulario interactivo que permite al usuario registrar:
  - Fecha (mediante un *Date Picker*).
  - Estado de ánimo (campo de texto libre).
  - Nivel de actividad física (mediante un *Slider* personalizado del 0 al 10).
  - Nivel de energía (controlado por botones interactivos que cambian el emoji para dar *feedback* visual inmediato).
- **Gestión del Historial (Lista dinámica):** Vista detallada con todos los registros pasados. Cada elemento de la lista utiliza un *DataTemplate* con colores dinámicos según el estado registrado, e incluye la funcionalidad de eliminar entradas específicas.
- **Panel de Estadísticas:** Módulo de cálculo interno que procesa los datos guardados para mostrar un resumen semanal, calculando automáticamente el promedio de actividad física y el promedio de energía del usuario.

## 💻 **Tecnologías**

- **Lenguaje**: C#
- **Framework**: .NET MAUI (Multi-platform App UI) / XAML
- **Enfoque destacado**: Creación de controles de usuario personalizados (Custom Controls), *Data Binding*, manipulación de colecciones (CRUD) y lógica de cálculo estadístico.

## ⚙️ **Estado del proyecto**

Finalizado. Proyecto educativo completado, con una interfaz de usuario altamente pulida y toda la lógica de registro, listado, borrado y estadísticas totalmente operativa.

<br><br><br>
<p align="center">
  <img src="https://github.com/user-attachments/assets/89e32b6a-4861-43ef-9402-a30df7113699" width="700" alt="Pantalla de Inicio - Libreta" />
  <br><br>
  <img src="https://github.com/user-attachments/assets/51309d0f-baa9-449e-856a-cc38b0da1bd1" width="700" alt="Formulario de Registro Diario" />
  <br><br>
  <img src="https://github.com/user-attachments/assets/43560e63-a36e-447f-a230-a2d145db1d48" width="700" alt="Historial de Registros" />
  <br><br>
  <img src="https://github.com/user-attachments/assets/195d2696-1554-4642-aadd-557a32dc7be9" width="700" alt="Panel de Estadísticas Semanales" />
</p>

```
