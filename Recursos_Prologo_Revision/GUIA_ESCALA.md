# Guía inicial de escala y retratos

## Referencia comprobada

El frame `Assets/_FateInUSA/Art/Prepared/Characters/Carlos/frame_r01_c01.png` mide 314 × 314 píxeles. Su importación registrada usa 128 píxeles por unidad, filtrado Point y pivote inferior centrado (0.5, 0). Esos 314 píxeles incluyen el lienzo transparente: no equivalen automáticamente a la altura visible del personaje.

## Estrategia de montaje

1. Colocar Carlos en pose de reposo y medir la altura **visible** desde sus suelas hasta su cabeza. Usarla como referencia de adulto; los números siguientes son objetivos artísticos aproximados, no medidas ya verificadas.
2. Comparar junto a él: puerta algo más alta que Carlos, banco aproximadamente a la altura de su cintura, maniquí de tamaño humano y farola claramente más alta. Ajustar cada pieza en contexto.
3. Para un sprite recortado: altura en unidades = altura del rectángulo del sprite en píxeles ÷ PPU × escala Y. Si hay margen transparente hay que medir la altura visible, no solamente el rectángulo.
4. Como regla de partida, usar pivote inferior centrado para elementos apoyados en el suelo; los retratos son interfaz y deben encuadrarse en su propio contenedor, no calibrarse por altura del mundo.
5. Mantener Point (sin filtrado suavizado) para las piezas pixel art y comprobar cada sprite a escala final. Las imágenes generadas tienen tamaños y densidades distintas, por lo que asignar 128 PPU a todas sin comprobar no garantiza que parezcan del mismo tamaño ni que sus píxeles coincidan.
6. Usar `banqueta_repetible_64.png` como candidato: sus extremos coinciden y la vista de ocho copias se revisó. Comprobar tamaño junto a Carlos y colisión independiente durante el montaje.

## Comparación visual inicial

`prueba_escala_propuesta.png` compara las alturas visibles elegidas para la maqueta, con Carlos como 1: casa 2,5; farola 2; banco 0,6; maniquí 0,96. Son proporciones artísticas de partida, no escalas ya aplicadas en Unity. La puerta queda por encima de Carlos y las bases se alinean. El entorno completo, la profundidad y las plataformas se deben comprobar al montarse.

## Retratos

`retrato_carlos_limpio.png`, `retrato_jose_limpio.png` y `retrato_ethan_con_gorra_limpio.png` fueron revisados sobre fondos claro y oscuro mediante los archivos `_comparacion.png`. La limpieza usa alfa binario con umbral 224, así que puede eliminar suavizado fino. Los originales permanecen disponibles. Falta comprobar recorte y alineación dentro de la caja de diálogo final.

`prueba_retratos_dialogo.png` muestra una maqueta estática de los tres retratos y el panel; ninguno se recorta en la muestra. La interfaz definitiva debe mostrar el retrato correspondiente al hablante y comprobar márgenes, texto largo y resolución real.

## Fuente

Unity define Pixels Per Unit como la cantidad de píxeles del sprite por unidad de espacio de mundo, y el pivote como el origen local de la imagen: https://docs.unity3d.com/6000.0/Documentation/Manual/texture-type-sprite.html
