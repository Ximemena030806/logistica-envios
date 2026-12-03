# Proyecto Integrador AED-1026 — Módulo del Integrante A (Windows Forms, .NET 8)

Requisitos: Visual Studio 2022 con la carga de trabajo **Desarrollo de escritorio de .NET** (o `dotnet` SDK 8 en Windows).
Abrir `LogisticaForms.csproj` y ejecutar (F5). Para medir tiempos, usar configuración **Release** (Ctrl+F5).

## Pestañas
| Pestaña | Fase | Qué hace |
|---|---|---|
| Red y ruteo (Dijkstra) | 2 y 5 | Grafo ponderado editable, Dijkstra con traza paso a paso, ruta resaltada, grafo no conexo |
| Flota y carga | 3 | Genera paquetes, los consume de la cola de prioridad y los reparte en vehículos (best-fit) |
| Búsqueda: índice vs secuencial | 4 | Benchmark + gráfica logarítmica + exportar PNG/CSV |
| Ordenamiento (QuickSort) | 6 | 10k/50k/100k, teórico vs empírico, exportar PNG/CSV |
| Pruebas y memoria | 7 | Casos de borde y verificación de memoria con el GC |

## Estructura
- `Logica/` — TDAs y algoritmos (sin colecciones de .NET). **Sin dependencias de Windows Forms.**
- `UI/` — pantallas, construidas por código (sin `.Designer.cs`, así no hay conflictos del diseñador en Git).

## Placeholders que sustituye el Integrante B
`Logica/Paquete.cs`, `Logica/ColaPrioridad.cs`, `Logica/IndiceGuias.cs`
Contrato: `ColaPrioridad` → `Insertar(Paquete)`, `Extraer(out Paquete)`, `Vacia`, `Tamano`; `IndiceGuias` → `Insertar(long,int)`, `Buscar(long,out int)`.
