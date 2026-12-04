# Guía de montaje del prólogo

## Recorrido

Construir el paisaje en este orden: calle de casas y tienda, plazoleta, callejón de búsqueda, patio de práctica y punto de encuentro para la transición. El concepto `referencia_barrio.png` sirve como guía visual; no es un nivel terminado. Dejar el recorrido suficientemente amplio y medir la duración real con diálogos e interacciones, pues la longitud por sí sola no garantiza 1–3 minutos.

## Capas

1. Fondo: `fondo_atardecer.png`.
2. Arquitectura: usar las versiones `arquitectura_*_limpio.png`.
3. Suelo visual: repetir `banqueta_repetible_64.png`; la imagen `banqueta_prueba_repeticion.png` muestra ocho copias.
4. Decoración: piezas `plazoleta_*_limpio.png`, `calle_*_limpio.png` y `patio_*_limpio.png`.
5. Actores y objetos: Carlos, José y objetos perdidos; no confundir los objetos perdidos con la evidencia posterior de la historia.
6. Física independiente: un suelo continuo y colliders sencillos para las superficies que se pueden pisar; triggers separados para interacción. Los elementos puramente decorativos no requieren colisión.

## Escala y orden

Tomar la altura visible de Carlos como referencia. Ajustar cada recurso junto a él: los PNG provienen de diferentes tamaños de lienzo y no tienen una escala universal comprobada. Para elementos apoyados, usar pivote inferior centrado y alinear la base visible con el suelo. Ver `GUIA_ESCALA.md`.

La maqueta `prueba_escala_propuesta.png` da proporciones iniciales (Carlos 1; casa 2,5; farola 2; banco 0,6; maniquí 0,96). No son parámetros aplicados a los prefabs ni una prueba jugable.

## Maniquí

- Reposo: alternar suavemente `maniqui_frame_00.png` y `maniqui_frame_01.png`, dejando más tiempo el cuadro neutral.
- Golpe: mostrar brevemente `maniqui_frame_02.png`, volver al neutral y permitir un nuevo golpe. La dirección de la reacción debe corresponder al lado del ataque.
- `vista_maniqui.html` es una vista preliminar en navegador; pulsar «Simular golpe». No es una prueba dentro de Unity.
- Los tres cuadros tienen lienzo 1024×1280 y base alineada; comprobar el pivote inferior y que el maniquí conserve el mismo tamaño al reproducirlos.

## Diálogo y transición

Usar `dialogo_panel_propuesta.png` como propuesta de marco y los retratos `retrato_carlos_limpio.png`, `retrato_jose_limpio.png` y `retrato_ethan_con_gorra_limpio.png`. La caja y el encuadre no están configurados como interfaz funcional.
La maqueta `prueba_retratos_dialogo.png` permite comparar retratos y legibilidad inicial, pero no sustituye una prueba de la interfaz a resolución real.

`carlos_herido_bala_limpio.png` es la pose fija de Carlos herido. Verificarla junto a José y el suelo antes de la cinemática. No sustituye la animación de caída ni una secuencia terminada.

## Ethan Ward

`Ethan_Frames_Revision/` contiene 16 cuadros PNG de 314×314. Fila 1: reposo; fila 2: caminar; fila 3: despegue, subida, caída y aterrizaje; fila 4: arma enfundada, levantando y apuntando. Se corrigió la mochila del cuadro de aterrizaje `ethan_r03_c04.png`; el anterior se conserva como `.backup`. La comparación `ethan_comparacion_fondos.png` es anterior a esa corrección. La limpieza usa alfa binario con umbral 224; no se ha probado la animación en Unity. La hoja original se conserva.

## Comprobación de entrega

Recorrer el nivel desde el inicio; probar caminar, saltar, recoger cada objeto, atacar el maniquí y llegar a la transición. Revisar controles, colisiones, encuadre, transparencias y texto a la resolución final. Cronometrar al menos una partida normal. Estas pruebas todavía no se han realizado con el nivel nuevo completo.
