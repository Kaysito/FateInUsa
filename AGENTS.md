# Instrucciones del proyecto para OpenCode

## Objetivo actual

Preparar recursos y código reutilizable antes de construir o modificar niveles en Unity.

## Restricciones activas

- Unity puede abrirse para importar recursos, ejecutar los menús del pipeline y validar resultados.
- Editar escenas `.unity` o Build Settings exige una aprobación explícita del usuario.
- No usar fondos panorámicos como piso. Todo suelo jugable debe ser un módulo visible con collider, capa `Ground` y `GroundModule2D`.
- No crear recursos duplicados: primero revisar `Assets/_FateInUSA/Art/Prepared`.
- Mantener sprites con filtro Point, sin mipmaps y sin compresión para preservar pixel art.
- Nunca guardar claves de API, tokens ni archivos `.env` en el repositorio.

## Orden de trabajo

1. Validar frames y módulos ya disponibles.
2. Preparar animaciones y prefabs de Carlos, José y enemigo.
3. Completar scripts de movimiento, combate, vida y patrulla.
4. Preparar módulos de suelo físico y decoración por capas.
5. Solo entonces construir el prólogo y el nivel.

## Piezas existentes

- Personajes: `Assets/_FateInUSA/Art/Prepared/Characters/`.
- Barrio Logan: `Assets/_FateInUSA/Art/Prepared/Modules/Logan/`.
- Ciudad/viaducto: `Assets/_FateInUSA/Art/Prepared/Modules/Ciudad/`.
- Comisaría: `Assets/_FateInUSA/Art/Prepared/Modules/Comisaria/`.
- Hoja de ruta: `ASSET_PLAN.md`.
