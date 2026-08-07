# Diario de Bienestar ✎ᝰ

Aplicación de escritorio diseñada para llevar un seguimiento personal del estado de ánimo, la energía y la actividad física con estética de cuaderno.

> **Contexto:** Desarrollé este proyecto para la asignatura de **Desarrollo de Interfaces** en mi segundo año de **DAM**. El objetivo era crear una aplicación de registro de datos (CRUD) con **.NET MAUI**, pero llevándolo al siguiente nivel a través de la personalización visual. Cada componente fue modificado con XAML para mantener una coherencia total con la temática de un "diario personal".

## Estado del proyecto

**Finalizado.** Proyecto educativo completado, con una interfaz de usuario pulida y toda la lógica de registro, listado, borrado y estadísticas totalmente operativa.

## Características y Tecnologías

- **Diseño inmersivo:** La interfaz imita elementos físicos del mundo real (libretas, post-its, clips, papel cuadriculado) y usa tipografías que simulan la escritura a mano.
- **Registro diario:** Formulario interactivo para guardar la fecha (*Date Picker*), estado de ánimo, nivel de actividad física (*Slider* del 0 al 10) y energía (con botones interactivos que cambian el emoji para dar *feedback* visual).
- **Gestión del historial:** Vista detallada con todos los registros pasados. Cada elemento utiliza un *DataTemplate* con colores dinámicos según el estado registrado, e incluye la funcionalidad de eliminar entradas.
- **Panel de estadísticas:** Módulo interno que procesa los datos guardados para mostrar un resumen semanal, calculando automáticamente el promedio de actividad y de energía.
- **Tecnologías:** Desarrollado en **C#** y maquetado con **.NET MAUI** (XAML).
- **Conceptos aplicados:** Creación de controles de usuario personalizados (*Custom Controls*), *Data Binding*, manipulación de colecciones (CRUD) y lógica de cálculo estadístico.

---

## Capturas

<p align="center">
  <img src="https://github.com/user-attachments/assets/89e32b6a-4861-43ef-9402-a30df7113699" width="650" alt="Pantalla de Inicio - Libreta" />
  <br><br>
  <img src="https://github.com/user-attachments/assets/51309d0f-baa9-449e-856a-cc38b0da1bd1" width="650" alt="Formulario de Registro Diario" />
  <br><br>
  <img src="https://github.com/user-attachments/assets/43560e63-a36e-447f-a230-a2d145db1d48" width="650" alt="Historial de Registros" />
  <br><br>
  <img src="https://github.com/user-attachments/assets/195d2696-1554-4642-aadd-557a32dc7be9" width="650" alt="Panel de Estadísticas Semanales" />
</p>
