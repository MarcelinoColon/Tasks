---
name: myapp-solid
description: Evalua componentes C# para detectar violaciones de los principios SOLID y recomendar mejoras de diseño.
---

# Evaluador de principios SOLID

## Objetivo
analizar un componente de software e identificar posibles problemas relacionados con los principios SOLID.

## Informacion necesaria
- Nombre del componente a evaluar.

## Pasos
1. Leer el componente seleccionado buscandolo como una biblioteca de clases C# en la solucion.
2. Identificar sus responsabilidades y dependencias.
3. Analizar el contexto necesario, incluyendo interfaces, clases base y consumidores.
4. Evaluar cada principio SOLID.
5. Identificar violaciones respaldadas por codigo.
6. Proponer mejoras justificadas.
7. Generar un reporte de evaluacion.

## Reglas
- No modificar codigo nunca.
- Solo vas a evaluar, no modificar codigo nunca.
- No asumir que toda clase necesita interfaces.
- No recomendar patrones innecesarios.
- Priorizar simplicidad y mantenibilidad.
- Distinguir violaciones confirmadas de riesgos.
- Indicar cuando falta contexto para evaluar.

## Formato de respuesta

Para cada hallazgo mostrar:

- Principio afectado.
- Componente y ubicacion.
- Evidencia encontrada.
- Explicacion del problema.
- Recomendacion de mejora.
- Clasificacion de problema: bajo, medio, alto.

Finalizar con un resumen de los principios evaluados.

