# Tasks: diseño de software y procesamiento de tareas

Este proyecto es una pequeña aplicación de consola en C# y .NET para crear tareas, consultarlas y procesarlas de forma asíncrona. También sirve como ejemplo práctico de varias ideas del curso **Diseño de Software con IA**: organizar el código con responsabilidades claras, depender de abstracciones y poder ampliar el comportamiento sin concentrar toda la lógica en un solo lugar.

La aplicación admite tres tipos de tarea: hacer una petición HTTP GET a la dirección indicada, guardar el contenido en un archivo de texto o mostrarlo en la consola. Los datos se mantienen en memoria mientras el programa está en ejecución.

> El curso también abordó inteligencia artificial, modelos de lenguaje, agentes y Skills. Este repositorio no integra un LLM ni un agente: esos temas se presentan aquí como parte del recorrido de aprendizaje, mientras que el código pone en práctica sobre todo los fundamentos de diseño y arquitectura.

## El recorrido del curso

### Empezar por diseñar

El curso comienza explicando qué significa diseñar software y por qué importa, especialmente en una época en que la IA puede generar código con rapidez. Generar código no sustituye la necesidad de entenderlo: un diseño claro ayuda a que el programa sea más fácil de cambiar, probar y mantener. También vimos la diferencia entre diseño y arquitectura, y dos cualidades importantes: la **cohesión** (que cada parte tenga un propósito relacionado) y el **bajo acoplamiento** (que las partes no dependan innecesariamente de los detalles de las demás).

A partir de ahí repasamos tres principios sencillos que ayudan a tomar decisiones cotidianas:

- **KISS**: procurar que la solución sea simple y entendible.
- **YAGNI**: no construir funcionalidades hipotéticas que todavía no hacen falta.
- **DRY**: evitar duplicar conocimiento o lógica que debería tener una sola fuente.

### Los fundamentos de C# y la programación orientada a objetos

Para poder hablar de diseño con ejemplos concretos, estudiamos C# y .NET, la instalación del SDK y el valor del tipado fuerte. Repasamos cómo los objetos representan estado, cómo protegerlo mediante encapsulamiento y cómo funcionan la herencia y el polimorfismo, tanto por sobreescritura como por sobrecarga de métodos.

También trabajamos con abstracciones, clases abstractas e interfaces; vimos cómo se relacionan los constructores con la herencia y cómo usar composición para construir comportamientos sin acoplar todo a una jerarquía. En este proyecto, por ejemplo, `TaskItem` representa una tarea y sus datos, mientras que interfaces como `ISave`, `IGet` e `IQueue` describen operaciones sin imponer cómo se llevan a cabo.

### SOLID en la práctica

El curso presentó los cinco principios SOLID como pautas para diseñar piezas de software que puedan evolucionar con menos fricción:

1. **Responsabilidad Única (SRP)**: cada componente debe tener un propósito bien delimitado.
2. **Abierto/Cerrado (OCP)**: poder extender el comportamiento sin tener que modificar continuamente el código central.
3. **Sustitución de Liskov (LSP)**: las implementaciones deben poder reemplazar a sus abstracciones sin romper las expectativas.
4. **Segregación de Interfaces (ISP)**: es preferible ofrecer contratos pequeños y enfocados en vez de interfaces que obliguen a depender de operaciones innecesarias.
5. **Inversión de Dependencias (DIP)**: la lógica principal debe depender de abstracciones, no de detalles concretos de infraestructura.

También estudiamos la **inyección de dependencias** y los **tipos genéricos**. En la aplicación, el punto de entrada registra las implementaciones y las entrega a los casos de uso y a la cola. Así, la lógica de aplicación trabaja con contratos y el programa puede conectar las piezas al iniciarse.

### De los modelos sencillos a los LLM

Antes de entrar en los modelos de lenguaje grandes, el curso introdujo la inteligencia artificial y el procesamiento del lenguaje natural. Usamos los modelos **N-grama** —incluidos los trigramas— para entender cómo se puede generar texto a partir de patrones observados en secuencias. Al implementarlos, exploramos el determinismo y la aleatoriedad, y vimos por qué un modelo basado únicamente en fragmentos locales tiene limitaciones para mantener contexto y producir respuestas coherentes.

Luego estudiamos qué es un **LLM**, cómo evolucionaron estos modelos y qué papel desempeñan las redes neuronales. El recorrido incluyó una implementación introductoria de una red neuronal, las redes recurrentes anteriores a los Transformers y la arquitectura Transformer. También revisamos las etapas y conceptos que permiten usar un modelo: entrenamiento, tokenización, embeddings e inferencia.

### Agentes de IA para desarrollar software

Un agente de IA no es solamente un modelo que responde texto: trabaja con contexto y puede seguir un ciclo de ejecución para realizar tareas. En el curso exploramos ese ciclo y las herramientas que un agente puede utilizar, como leer y modificar archivos, consultar la web y ejecutar comandos.

También vimos cómo orientar su trabajo con archivos de instrucciones, convenciones y tecnologías explícitas. Con ese contexto, el agente puede ayudar a crear código, pero sus resultados siguen necesitando revisión y un diseño que el equipo pueda comprender y mantener.

### Diseñar con interfaces y con ayuda de IA

Practicamos un flujo de diseño asistido por IA que comienza al iniciar un proyecto y definir sus instrucciones. En vez de pedir una implementación completa sin estructura, se pueden definir primero las interfaces y después pedir implementaciones y casos de uso que respeten esos contratos.

El mismo enfoque permite trabajar con inyección de dependencias e intercambiar implementaciones. En este repositorio se ve esa idea con `ITaskStrategy`: cada estrategia implementa un contrato común, y la aplicación puede recibir varias estrategias sin que la cola necesite conocer todos sus detalles internos.

### Separar responsabilidades por capas

El principio de **Separación de Responsabilidades (SoC)** nos llevó a organizar un proyecto en componentes y capas. En esta solución, la organización se refleja así:

- **Domain**: contiene `TaskItem` y `TaskType`, el modelo y los tipos fundamentales del dominio.
- **Application**: contiene los casos de uso `SaveUseCase` y `GetUseCase`, además de los contratos que necesitan.
- **Data**: implementa el almacenamiento en memoria mediante `ItemMemoryRepository`.
- **ProcessQueue**: procesa tareas en segundo plano y contiene las estrategias para cada tipo.
- **ConsoleApp**: es el punto de entrada, presenta el menú y conecta las implementaciones mediante inyección de dependencias.

Los casos de uso coordinan acciones sin incorporar los detalles de almacenamiento o ejecución. Por ejemplo, al guardar una tarea, `SaveUseCase` la registra y la envía a la cola. La cola la procesa de forma asíncrona y actualiza su estado si la estrategia termina correctamente. El repositorio conserva los elementos en memoria y permite consultarlos durante la sesión.

### Evolucionar el software y refactorizar con patrones

El curso mostró cómo usar instrucciones para comprender y modificar un proyecto existente, cambiar infraestructura o interfaces de aplicación y refactorizar componentes con ayuda de IA. La idea es avanzar sobre la estructura real del código y revisar los cambios, no tratar cada petición como si partiera de cero.

Como ejemplo de refactorización, estudiamos el patrón **Strategy**: definir un contrato, crear implementaciones intercambiables y dejar que un contexto delegue en la opción adecuada. Aquí, `TaskProcessQueue` selecciona la estrategia correspondiente al tipo de tarea. `HttpTaskStrategy` realiza la petición HTTP, `FileTaskStrategy` escribe el contenido en un archivo y `ConsoleTaskStrategy` lo imprime. Para añadir otro comportamiento, se puede implementar `ITaskStrategy` y registrarlo en el punto de entrada, sin convertir la cola en una colección de condiciones específicas para cada operación.

### Skills para trabajar con IA

Por último, aprendimos qué es un **Skill** y cómo construir uno mediante instrucciones de un solo paso (*one-shot prompting*). Vimos cómo crear un Skill para evaluar principios SOLID y complementarlo con referencias, recursos (*assets*) y código ejecutable. Estos recursos permiten convertir instrucciones y conocimiento especializado en una guía reutilizable para tareas de desarrollo.

## Cómo ejecutar el proyecto

Necesitas tener instalado el SDK de .NET 10. Desde la carpeta raíz del repositorio, ejecuta:

```powershell
dotnet restore Tasks.slnx
dotnet build Tasks.slnx
dotnet run --project ConsoleApp/ConsoleApp.csproj
```

Al iniciar, la consola permite crear una tarea, mostrar las tareas registradas o salir. Al crearla, se solicita un nombre, un dato y el tipo de operación:

- **HTTP**: `Data` debe contener la URL a la que se enviará una petición GET.
- **File**: `Data` es el contenido que se escribe en un archivo `<Nombre>.txt` en la raíz del repositorio.
- **CONSOLE**: se muestran el nombre y el contenido de la tarea en la consola.

Las tareas se procesan en segundo plano. Por eso, que una tarea se haya agregado a la cola no significa necesariamente que su operación ya haya terminado. Su estado cambia a completado cuando la estrategia informa que la operación tuvo éxito. El almacenamiento es en memoria, así que los datos no se conservan al cerrar el programa.

## En resumen

A lo largo del curso aprendimos que diseñar software va mucho más allá de escribir código: implica entender el problema, separar responsabilidades y tomar decisiones que permitan que una solución siga siendo clara y útil a medida que evoluciona. Ese criterio de diseño es también lo que nos permite aprovechar mejor la IA: darle una dirección clara, evaluar sus propuestas e integrarlas de forma coherente en un proyecto.

El foco estuvo en aprender a trabajar con herramientas de IA para el desarrollo de software. Vimos cómo proporcionar contexto mediante archivos de instrucciones, orientar a los agentes para que trabajen con el código, los archivos, la web y los comandos, y colaborar con ellos para crear o modificar funcionalidades. También aprendimos a crear Skills reutilizables y enriquecerlos con referencias, assets y código ejecutable, de modo que el agente pueda seguir criterios y conocimientos específicos.

Para aplicar estas herramientas con buenos resultados, exploramos cómo definir interfaces antes de pedir implementaciones, organizar el software por capas, mantener separadas las responsabilidades y guiar la evolución de un proyecto existente. Principios como SOLID y patrones como Strategy ayudan a que tanto el código como los cambios propuestos por la IA sean más claros, extensibles y fáciles de revisar. El curso también nos dio los fundamentos de IA y LLM necesarios para comprender mejor las capacidades y límites de estas herramientas.

La principal conclusión es que no basta con pedirle código a la IA: hay que saber darle contexto, instrucciones y herramientas adecuadas, y contar con fundamentos de diseño para orientar y validar el resultado. Cuando combinamos esas habilidades, la IA se convierte en una aliada mucho más efectiva para construir y mantener software.