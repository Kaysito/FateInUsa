# Revisión técnica de los recursos del prólogo

Estado: **en revisión; no presentar como paquete terminado**.

## Hallazgos verificables

- Las versiones originales `arquitectura_casa.png`, `arquitectura_tienda.png`, `arquitectura_muro_porton.png`, `patio_cerca.png` y `patio_porton.png` se conservaron. Hay versiones alternativas con sufijo `_limpio.png`, con alfa binario y lienzo recortado, comprobadas visualmente sobre fondos claro y oscuro en imágenes `_comparacion.png`. Los huecos de las dos mallas muestran el fondo. La limpieza usa umbral alfa 224 y podría perder detalles semitransparentes finos: revisar a tamaño final.
- `suelo_banqueta_candidato.png`: sus extremos izquierdo y derecho difieren en 713 de 724 filas; no se ha demostrado que sea repetible sin costuras.
- `banqueta_repetible_64.png`: copia del recurso existente `Assets/_FateInUSA/Art/Prepared/TerrainTiles/Logan/sidewalk_concrete.png`. Comprobación exacta: 0 filas diferentes entre bordes izquierdo y derecho (64/64). `banqueta_prueba_repeticion.png` muestra ocho copias contiguas sin huecos visibles a resolución original. Falta comprobar escala junto al personaje dentro del montaje.
- Las versiones individuales generadas de las hojas no son recortes exactos: pueden cambiar proporciones y detalles. Sus lienzos tienen tamaños dispares y no tienen una escala común verificada.
- Los retratos individuales existen, incluido `retrato_ethan_con_gorra.png`, pero aún requieren revisión de contornos y tamaños de presentación.
- Los lienzos de retrato miden: Carlos 1312×1199, José 1318×1193 y Ethan con gorra 1312×1199; las cuatro esquinas superiores izquierdas comprobadas tienen alfa 0. Esto no verifica todos los bordes ni el encuadre en la interfaz.
- El fotograma original de Carlos mide 314×314 píxeles; como referencia de lienzo, casa limpia 932×1348, cerca 1184×900, banco 1132×686 y maniquí 873×1144. Estas dimensiones heterogéneas no determinan por sí mismas la altura visible ni una escala correcta en Unity. No importar todos con el mismo PPU suponiendo que tendrán proporciones coherentes.
- `carlos_herido_bala_limpio.png` es una variante de pose fija con una marca discreta de disparo. Se revisó sobre fondo claro y oscuro (`carlos_herido_bala_comparacion.png`); los originales se conservan. Falta verificar su tamaño junto a José en el motor.
- El maniquí dispone de `maniqui_frame_00.png` (neutro), `maniqui_frame_01.png` (oscilación leve) y `maniqui_frame_02.png` (golpe). Los tres usan lienzos 1024×1280 y la misma línea inferior; `maniqui_comparacion_frames.png` permite compararlos. Se revisaron como imágenes estáticas, no como una animación en movimiento. La escala exacta, temporización y reacción a ataques deben comprobarse durante el montaje.
- Se prepararon y revisaron sobre fondo claro y oscuro versiones `_limpio.png` de 15 objetos individuales: farola, buzón, hidrante, bote, maniquí, gorra, llaves, mochila, blanco, equipo, caja, borde de ladrillo, árbol, banco y jardinera. Se conservaron los originales. La limpieza binariza alfa con umbral 224; verificar acabado y escala definitiva en montaje.

## Pendiente antes del montaje

1. Revisar alfa de retratos, Carlos herido e interfaz de diálogo, que no se incluyeron en la limpieza de 20 piezas de entorno.
2. Separar o recortar sin alterar diseño y normalizar escala por referencia a los sprites originales de Carlos y José.
3. Ajustar la escala de `banqueta_repetible_64.png` al personaje en el montaje; la repetición visual a resolución original está comprobada.
4. Comprobar pivotes en la base y escala de cada recurso dentro del montaje; la malla ya se revisó sobre dos fondos a tamaño de comparación.
5. Preparar reacción del maniquí, interfaz de diálogo y poses faltantes.
6. Probar los recursos en el motor y comprobar el recorrido completo. Nada de esto está verificado en Play Mode.
