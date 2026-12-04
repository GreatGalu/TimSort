# TimSort (.NET 10)

Implementación genérica y estable del algoritmo de ordenamiento **TimSort** en C# sobre **.NET 10**, acompañada de una aplicación de escritorio Windows Forms para análisis visual paso a paso, una suite de pruebas unitarias con xUnit y una aplicación de consola para benchmarking comparativo.

---

## Arquitectura de la Solución

La solución (`TimSort.sln`) está organizada en tres proyectos independientes que comparten la misma implementación del algoritmo sin duplicación de lógica:

| Proyecto | Tipo | Framework | Responsabilidad |
| :--- | :--- | :--- | :--- |
| `TimSort` | Aplicación Windows Forms | `net10.0-windows` | Interfaz gráfica para generar o importar datos (`int`, `double`, `char`, `string`, `CustomItem`), ordenar en sentido ascendente o descendente, visualizar barras en tiempo real, inspeccionar matriz de pasadas, bitácora de movimientos y exportar resultados. |
| `TimSort.Benchmark` | Aplicación de Consola | `net10.0` | Ejecución de pruebas de rendimiento con calentamiento JIT, semilla fija `Random(42)`, cálculo de mediana con `Stopwatch`, comparación frente a `MergeSort` de referencia y `Array.Sort`, y exportación automática a `benchmark_results.csv`. |
| `TimSort.Tests` | Proyecto de Pruebas (xUnit) | `net10.0-windows` | Validación automatizada de `TimSort.Sort` para los cuatro tipos requeridos (`int`, `double`, `char`, `string`), casos borde y preservación de estabilidad. |

### Estructura Interna del Proyecto Principal (`TimSort/`)

- `Algorithms/TimSort.cs`: Implementación genérica de `TimSort` (`InsertionSort` por bloques `minRun` + `Merge` iterativo), verificación formal de orden (`VerifySorted`), métricas (`ComparisonCount`, `MovementCount`), captura opcional de instantáneas y ejecución asíncrona para animación (`SortVisualAsync`).
- `Models/`: Entidades y estructuras de telemetría (`CustomItem`, `SortMetrics`, `SortStepSnapshot`, `SortVisualUpdate`).
- `Services/`:
  - `IDataStrategy.cs`: Patrón Strategy genérico (`DataStrategy<T>`) para desacoplar la interfaz de los tipos de datos y calcular alturas normalizadas en el visualizador.
  - `NormalizedComparers.cs`: Comparadores insensibles a mayúsculas, minúsculas y diacríticos (`NormalizedStringComparer` y `NormalizedCharComparer`) con soporte para la letra `ñ` y cálculo de peso posicional en base 28.
  - `FileHandler.cs`: Lectura y escritura en formatos `.txt`, `.csv`, `.json` y `.xml`, además de generación de datos de prueba.
  - `DoubleBufferedPanel.cs` y `SoundService.cs`: Soporte de renderizado sin parpadeo y retroalimentación sonora opcional.
- `MainForm.cs` / `MainForm.Designer.cs`: Formulario principal con pestañas de visualización, matriz de pasos, comparativa Original vs. Ordenado, bitácora de movimientos, trazabilidad y copia rápida de métricas al portapapeles.

---

## Requisitos

- **.NET 10 SDK** (`10.0` o superior).
- **Sistema Operativo**: Windows (requerido para ejecutar la aplicación `TimSort` WinForms y el proyecto `TimSort.Tests` que la referencia). El proyecto `TimSort.Benchmark` es multiplataforma sobre `net10.0`.
- **IDE opcional**: Visual Studio 2022 / 2026 con soporte para .NET 10.

---

## Compilación y Ejecución

### Desde la consola (CLI de .NET)

Sitúese en la raíz del repositorio (donde se encuentra `TimSort.sln`):

1. **Compilar toda la solución en modo Release:**
   ```powershell
   dotnet build TimSort.sln -c Release
   ```

2. **Ejecutar la aplicación gráfica (Windows Forms):**
   ```powershell
   dotnet run --project TimSort\TimSort.csproj -c Release
   ```

3. **Ejecutar el benchmark comparativo (genera `benchmark_results.csv`):**
   ```powershell
   dotnet run --project TimSort.Benchmark\TimSort.Benchmark.csproj -c Release
   ```

4. **Ejecutar todas las pruebas unitarias:**
   ```powershell
   dotnet test TimSort.sln
   ```

### Desde Visual Studio

1. Abra el archivo `TimSort.sln`.
2. Seleccione la configuración de compilación **Release** (recomendada para mediciones de tiempo) o **Debug**.
3. Establezca como proyecto de inicio `TimSort` (para la interfaz gráfica) o `TimSort.Benchmark` (para la consola de rendimiento) y presione **F5** o **Ctrl+F5**.
4. Para correr la suite de pruebas, abra el **Explorador de pruebas** (*Test Explorer*) y ejecute todas las pruebas de `TimSort.Tests`.

---

## Complejidad Asintótica de la Implementación

En esta implementación, el algoritmo divide el arreglo de tamaño $n$ en sub-bloques de longitud $\text{minRun} \in [16, 32]$ ordenados mediante `InsertionSort` y posteriormente los fusiona de forma iterativa mediante `Merge` con sublistas auxiliares.

| Caso | Complejidad Temporal | Espacio Auxiliar | Observación Técnica |
| :--- | :--- | :--- | :--- |
| **Mejor caso ($\Omega$)** | $\Omega(n \log n)$ para $n > 32$ ($\Omega(n)$ si $n \le 32$) | $O(n)$ | Con $n \le 32$ solo interviene `InsertionSort` en orden lineal sobre datos ya ordenados; para $n > 32$ se ejecutan las pasadas iterativas de `Merge`. |
| **Caso promedio ($\Theta$)** | $\Theta(n \log n)$ | $O(n)$ | Ordenamiento local en bloques `minRun` seguido de $\lceil \log_2(n / \text{minRun}) \rceil$ niveles de fusión. |
| **Peor caso ($O$)** | $O(n \log n)$ | $O(n)$ | Cota superior garantizada independientemente de la distribución inicial de entrada. |
| **Estabilidad** | Estable | — | En `InsertionSort` no se desplazan elementos iguales y en `Merge` se prioriza siempre la sublista izquierda ante igualdad (`<=` ascendente / `>=` descendente). |

*Nota sobre memoria en modo visual/bitácora:* Durante corridas de rendimiento (`recordSteps: false`), la memoria auxiliar se limita a $O(n)$ por los búferes de fusión. Cuando se activa el registro de trazabilidad e instantáneas en la interfaz gráfica (`recordSteps: true`), el consumo adicional depende del número de pasos capturados (acotado por `MaxTraceSteps`).
