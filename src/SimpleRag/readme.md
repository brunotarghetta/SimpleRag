# SimpleRag

Aplicación de consola didáctica para entender las primeras piezas de un RAG: cargar documentos, dividirlos en fragmentos, crear un índice de palabras y recuperar los fragmentos que coinciden con una pregunta.

> Esta versión todavía no usa embeddings ni un modelo de IA. Busca coincidencias de palabras normalizadas; por eso no entiende sinónimos ni corrige errores de tipeo.

## Requisitos

- .NET SDK instalado.
- Los archivos Markdown de prueba dentro de la carpeta `Documents`.

## Estructura esperada

```text
SimpleRag/
├── Documents/
│   ├── cancelacion.md
│   └── asignacion.md
├── Program.cs
├── SimpleRag.csproj
└── README.md
```


Documentos de ejemplo
Documents/cancelacion.md
# Cancelar una operación

Para cancelar una operación, el usuario debe indicar su identificador.

La operación solo puede cancelarse si todavía no fue ejecutada.

El sistema debe registrar quién solicitó la cancelación y la fecha.

Documents/asignacion.md
# Asignar un broker

Para asignar un broker, la operación debe estar en estado pendiente.

El usuario debe seleccionar un broker aprobado para el mercado correspondiente.

El sistema registra el broker seleccionado y quién realizó la asignación.

Configurar la copia de documentos
La aplicación busca Documents junto al ejecutable. Para que los archivos del proyecto se copien allí al compilar, agregá este bloque dentro de SimpleRag.csproj, antes de </Project>:
<ItemGroup>
  <None Update="Documents\**\*"
        CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>

Ejecutar
Desde la carpeta que contiene SimpleRag.csproj:
dotnet run

Al iniciar, la aplicación informa cuántos fragmentos indexó. Escribí una pregunta en la consola. Para cerrar, escribí salir o presioná Enter en una pregunta vacía.

Preguntas para probar:
¿Qué condición debe cumplirse para cancelar una operación?
¿Qué se necesita para asignar un broker?
¿Quién debe indicar el identificador?

La consola imprime hasta tres fragmentos con mayor puntaje y el nombre del archivo de origen. Si ningún término de búsqueda coincide, informa que no encontró fragmentos relacionados.
¿Qué hace el programa?
1. Carga e indexado
Al arrancar, el programa:
1. Lee cada archivo .md de Documents.
2. Divide el texto por párrafos separados por líneas en blanco. Cada párrafo se convierte en un fragmento (Chunk).
3. Normaliza las palabras: las convierte a minúsculas y aplica algunas equivalencias simples, por ejemplo cancelarse y cancelación se convierten en cancelar.
4. Ignora algunas palabras comunes, como la, una, de y para.
5. Crea un índice invertido que relaciona cada palabra con los identificadores de los fragmentos donde aparece.
Ejemplo simplificado:
"cancelar"   → fragmentos 1 y 3
"broker"     → fragmentos 4 y 5
"pendiente"  → fragmento 5

Es parecido al índice de un libro: permite encontrar qué fragmentos contienen una palabra sin revisar manualmente todos los documentos.
2. Búsqueda
Cuando escribís una pregunta, el programa aplica la misma normalización, busca cada palabra en el índice y suma un punto al fragmento que la contiene. Después muestra los fragmentos con más puntos.

3. Límite de esta demo
La aplicación solo recupera texto; no redacta una respuesta con IA. Además, comparar palabras no equivale a buscar por significado:
- cancelar puede coincidir con cancelarse porque agregamos una equivalencia explícita.
- anular no coincide con cancelar a menos que agreguemos esa equivalencia.
- Un error de tipeo, como opearación, no coincide con operación.
Un RAG con búsqueda semántica suele usar embeddings para encontrar texto relacionado por significado, aunque las palabras no sean iguales. Luego pasa los fragmentos recuperados a un modelo de IA para que redacte una respuesta basada en ellos.

Si no aparece el fragmento esperado
1. Revisá que el archivo esté en Documents y tenga texto.
2. Confirmá que SimpleRag.csproj incluya la regla de copia indicada arriba.
3. Cerrá y volvé a ejecutar la aplicación para que cargue los archivos actuales.
4. Probá una pregunta sin errores de tipeo y que use palabras presentes en el documento, por ejemplo: ¿Se puede cancelar una operación?
5. Si la pregunta contiene cancelar pero no aparece ningún fragmento de cancelación, imprimí temporalmente la lista chunks después de cargar los archivos. Así verificás qué contenido leyó el programa desde la carpeta de salida.
Próximos pasos posibles
- Agregar más reglas de normalización o una búsqueda más avanzada.
- Reemplazar el índice por palabras con embeddings y una base vectorial.
- Enviar la pregunta y los fragmentos recuperados a un modelo para generar una respuesta con referencias a los documentos.


