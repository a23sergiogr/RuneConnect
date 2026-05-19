# **Game Design Document (GDD) – Rune Connect**
*Un acction roguelite táctico donde la precisión y la velocidad al dibujar runas deciden tu destino.*


## **Tarea UD02**
---

## **Temática**
**Rune Connect** es un juego ambientado en un **mundo de magia arcana y ruinas olvidadas**, donde los hechiceros dibujan runas en cuadrículas sagradas para invocar poderes y sobrevivir. La temática mezcla **misterio, urgencia y maestría**, con un estilo visual que evoca **libros de hechizos antiguos y geometría sagrada**.

**Pilares temáticos:**
- **Precisión bajo presión:** La magia no es un don, es una habilidad que se domina con práctica y calma.
- **Estrategia minimalista:** Cada movimiento y trazo cuenta; no hay espacio para errores.
- **Progresión orgánica:** Las runas se desbloquean como si fueran secretos de un grimorio, y los enemigos reflejan los peligros de un mundo donde la magia es poder y riesgo.

---

## **Género y Subgéneros**
**Género principal:**
- **Roguelite táctico por turnos** con elementos de **acción en tiempo real limitado**.

**Subgéneros:**
1. **Action-Puzzle:** La mecánica de dibujar runas conectando puntos es un puzzle en tiempo real.
2. **Roguelite de progresión:** Desbloqueo permanente de runas y mejoras entre partidas.
3. **Estrategia minimalista:** Combina la simplicidad de un tablero pequeño con la profundidad de la gestión de recursos (tiempo, runas, posición).

**Características clave (Key Features):**
- **Sistema de runas:** Dibujar patrones en una cuadrícula de puntos para lanzar hechizos.
- **Turnos con límite de tiempo:** 2 segundos por turno para moverse y dibujar, con enemigos que actúan inmediatamente después.
- **Progresión basada en habilidad:** Mejorar en la precisión y velocidad del dibujo es tan importante como la estrategia.
- **Enemigos con comportamientos únicos:** Cada enemigo tiene un movimiento y patron de ataque diferente

**Punto de vista:**
- **vista cenital** con un enfoque claro en la cuadrícula de runas y el tablero de movimiento.
- **Estilo visual:** Líneas limpias y colores vibrantes para las runas, con un ambiente oscuro y misterioso para los escenarios.

---

## **Elevator Pitch**
*"¿Puedes mantener la calma bajo presión? En **Rune Connect**, cada segundo cuenta mientras dibujas hechizos en una cuadrícula de puntos para sobrevivir a hordas de enemigos. Un error, y serás historia. Un trazo perfecto, y serás leyenda. ¿Estás listo para dominar el arte de las runas?"*

---

## **Método MoSCoW**

### **Must Have (Imprescindibles)**
- [ ] Sistema de turnos con límite de tiempo.
- [ ] Cuadrícula de 4x4 puntos para dibujar runas.
- [ ] 4 runas básicas con patrones simples.
- [ ] 3 tipos de enemigos con comportamientos únicos.
- [ ] Movimiento en tablero de 5x5 casillas.
- [ ] Sistema de detección de trazos para validar runas.
- [ ] Feedback visual/sonoro para runas correctas/incorrectas.
- [ ] Barra de tiempo que se agota durante el turno.

### **Should Have (Debería tener)**
- [ ] 2 runas avanzadas (patrones de 4 puntos).
- [ ] Objetos consumibles (ej: "Tiza mágica" para +tiempo).
- [ ] Progresión entre partidas (desbloqueo de runas).
- [ ] Jefes con mecánicas únicas (ej: Lich que altera la cuadrícula).
- [ ] Efectos visuales para hechizos (partículas, animaciones).

### **Could Have (Podría tener)**
- [ ] Runas combinadas.
- [ ] Sistema de puntuación basado en velocidad y precisión.
- [ ] Niveles generados proceduralmente.
- [ ] Enemigos con debilidades a runas específicas.
- [ ] Personalización de patrones de runas.

### **Won't Have (No tendrá, por ahora)**
- [ ] Historia narrativa compleja (el enfoque es la acción).
- [ ] Gráficos 3D (se prioriza 2D estilizado).
- [ ] Multijugador competitivo.
- [ ] Sistema de crafting de runas.
- [ ] Misiones secundarias o diálogos.

---

## **Inspiración: Menús de Videojuegos**

### **1. *Into the Breach* (Menú de Selección de Nivel)**
**Motivo:**
- **Claridad y minimalismo:** Muestra toda la información relevante (enemigos, objetivos, recompensas) en una sola pantalla, sin saturar al jugador.
- **Estilo visual coherente:** Usa colores fríos y un diseño geométrico que refleja la temática táctica del juego.
- **Feedback inmediato:** Al seleccionar un nivel, se resaltan las amenazas y recompensas, ayudando a tomar decisiones rápidas.
**Aplicación en *Rune Connect*:**
  - Diseñar el menú de selección de runas con un estilo similar: **iconos grandes, información clara y resaltado de efectos**.

### **2. *The Binding of Isaac* (Menú de Objetos)**
**Motivo:**
- **Variedad visual:** Cada objeto tiene un sprite único y un efecto descrito de forma concisa, lo que facilita la elección estratégica.
- **Organización intuitiva:** Los objetos se muestran en una cuadrícula, permitiendo compararlos rápidamente.
- **Sensación de progresión:** Ver los objetos desbloqueados motiva a seguir jugando.
**Aplicación en *Rune Connect*:**
  - Usar un **menú de runas desbloqueables** con sprites distintivos y descripciones breves de sus efectos, organizado en una cuadrícula limpia.

---
## **Tarea UD03**
---

## **1. Mecánicas**
*(Clasificadas por prioridad y alcance en el juego)*

### **Mecánicas Primarias** *(Core Gameplay)*
| **Mecánica**               | **Tipo**         | **Necesidad**       | **Reglas**                                                                                     |
|-----------------------------|------------------|----------------------|-----------------------------------------------------------------------------------------------|
| **Dibujo de Runas**         | Primaria         | Imprescindible      | Conectar puntos en cuadrícula 4x4. Feedback visual/sonoro.                          |
| **Turnos Limitados**        | Primaria         | Imprescindible      | 2s por turno. Barra de tiempo visible.                          |
| **Movimiento en Tablero**   | Primaria         | Imprescindible      | Mover 1 casilla por turno en tablero. WASD/toque.                                            |
| **Sistema de Hechizos**     | Primaria         | Imprescindible      | Cada runa tiene efecto único.              |
| **Progresión de Runas**     | Secundaria       | Importante          | Elegir 1 runa nueva o mejorar existente entre niveles. Menú con descripciones.                  |
| **Objetos Consumibles**     | Secundaria       | Deseable            | Encontrados en cofres.                      |
| **Enemigos con Patrones**   | Secundaria       | Importante          | Cada enemigo tiene comportamiento único.
| **Runas Combinadas**       | Terciaria        | Opcional            | Combinar 2 runas. Requiere runas avanzadas.                     |
| **Jefes con Mecánicas Únicas** | Terciaria      | Opcional            |                |



### **Mecánicas del Sistema/NPCs**
| Mecánica                     | Descripción                    |
|------------------------------|---------------------------------------------------------------|
| **IA de Enemigos**           | Los enemigos priorizan moverse hacia el jugador, pero algunos (ej: Bruja) tienen habilidades únicas como maldecir runas.                                                                             |
| **Eventos Aleatorios**       | Casillas especiales en el tablero pueden alterar el tiempo.                                                                              |
| **Sistema de Guardado**      | El juego guarda el progreso de runas desbloqueadas y puntuaciones máximas entre partidas.                                                                                                                   |

---


## **2. Narrativa**

### **Idea**
*"Un viaje al inframundo para desafiar a la muerte misma, trazo a trazo."*

### **Logline**
Luna, una hechicera aprendiz, desciende al inframundo para **recuperar el alma de Misu**, su gato, quien murió de forma natural pero cuyo espíritu fue **robado por un demonio menor** antes de que pudiera descansar en paz.

### **Sinopsis**
En un pueblo donde la magia se practica mediante **runas trazadas a mano**, Luna vive con su gato Misu, su único compañero desde la muerte de sus padres. Cuando Misu **muere de viejo**, su espíritu es **robado por un demonio menor** que lo arrastra al inframundo antes de que pueda cruzar al más allá. Desconsolada, Luna descubre un **ritual prohibido** en un grimorio antiguo: y decide abrir un portal al inframundo, pero **solo quienes dominan el arte de las runas** pueden sobrevivir allí.

### **Arquetipo Narrativo: Descenso a los Infiernos**
*(Adaptado a una historia de pérdida, duelo y redención)*

#### **Estructura del Viaje:**
1. **La Pérdida (El Mundo Ordinario):**
   - Misu muere de forma natural (vejez). Luna, devastada, **intenta un ritual prohibido** para recuperarlo.
   - *Evento desencadenante:* El ritual abre un portal al inframundo, pero **el precio es alto**: si Luna falla, su alma quedará atrapada allí.

2. **Los Círculos del Inframundo (Niveles):**
   Cada nivel representa una **etapa del duelo**, pero adaptado a las pruebas del inframundo.

3. **El Encuentro con el Guardián (Jefe Final):**
   - **Belzebuth**

4. **La Elección Final (Múltiples Finales):**
   - **Aceptación (Final Bueno):**
     - **Resultado:** Misu **desaparece en paz**, y Luna regresa al mundo de los vivos.
     - *Escena post-créditos:* Luna adopta un gatito negro (similar a Misu) y sonríe por primera vez.
   - **Negación (Final Trágico):**
     - Luna **fuerza a Misu a regresar** usando una runa prohibida.
     - **Resultado:** Misu **vuelve como un espíritu corrompido**, y Luna **pierde su humanidad**.
     - *Escena post-créditos:* Misu ataca a un aldeano; Luna lo observa con horror.

---

## **3. Personaje Principal: Luna**

**Nombre:** Luna

---

### **Importancia en el Juego**
- **Protagonista y avatar del jugador**, cuya motivación es **recuperar el espíritu de Misu**, su gato.
- Su viaje refleja las **etapas del duelo** (negación, ira, aceptación), vinculado a la **progresión de runas** (de torpeza a precisión).

---

### **Rasgos Característicos**

#### **Físicos:**
- **Apariencia:** Joven, pelo negro despeinado con mechas plateadas, túnica morada.
- **Objetos clave:**
  - **Collar de Misu**.

#### **Psicológicos:**
- **Personalidad:** Testaruda pero frágil. Su amor por Misu la impulsa a superar sus límites.
- **Miedos:** Que Misu la olvide o quedar atrapada en el inframundo.
- **Motivación:** *"Quiero recuperar a mi gato"*

---

### **Transformación en el Juego**
1. **Negación (Niveles 1-2):**
2. **Ira/Negociación (Niveles 3-4):**
3. **Aceptación (Niveles 5-7):**

---
**Consistencia:**
- Su arco emocional se refleja en la **mejora del dibujo de runas** y en las **elecciones narrativas** (objetos, finales).


## **4. Onboarding**
*(Cómo introducir al jugador en el juego de manera intuitiva y progresiva)*

### **Fase 1: Tutorial Inicial (Nivel 1 – Ruinas del Templo)**
1. **Movimiento Básico:**
   - El juego muestra un **tutorial interactivo** donde el jugador debe moverse 1 casilla (tecla WASD o toque).

2. **Dibujo de Runas:**
   - Aparece una **cuadrícula 4x4** con puntos brillantes.
   - El juego **resalta el patrón de la runa 🔥** (diagonal) y pide al jugador que lo repita.
   - *Feedback:* Si el jugador falla, el juego muestra el patrón correcto y permite reintentar sin penalización.

3. **Primer Hechizo:**
   - El jugador lanza su primer hechizo y derrota a un esqueleto.

4. **Barra de Tiempo:**
   - Se introduce la **barra de tiempo** en la parte superior de la pantalla.

5. **Enemigos y Estrategia:**
   - Aparece un **segundo esqueleto** y el juego sugiere moverse antes de dibujar.
---

## **5. Economía**

### **Monedas: Almas**
- **Obtención:**
  - Derrotar enemigos.
  - Cofres.
- **Uso:**
  - Comprar objetos en la **Tienda de Vexis** (solo para la partida actual).
  - **No se guardan** entre partidas.

### **Estrategia**
- **Elecciones difíciles:** No puedes comprar todo.
- **Precios aumentan** en niveles posteriores.
- **Costos ocultos:** Algunos objetos tienen **efectos negativos**.

---

## **6. Framework MDA**

### **Mecánicas (Rules)**
- **Dibujo de runas en cuadrícula 4x4.**
- **Turnos de 2 segundos (0.5s movimiento + 1.5s dibujo).**
- **Sistema de hechizos con efectos únicos.**
- **Enemigos con patrones de movimiento y ataque predecibles.**
- **Progresión de runas y objetos consumibles.**

---
### **Dinámicas (Gameplay)**
| Mecánica               | Dinámica Resultante                                                                                                                                 | Emoción/Experiencia del Jugador                                                                 |
|------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------------|
| **Límite de tiempo**   | El jugador debe **priorizar acciones rápidas** y aceptar riesgos (ej: moverse vs. dibujar una runa compleja).                                  | **Presión y adrenalina.**                                                                       |
| **Patrones de runas**  | El jugador **memoriza y optimiza** trazos para maximizar eficacia.                                                                                 | **Satisfacción al dominar** un patrón.                                                         |
| **Sistema de Flow**    | Encadenar runas perfectas **recompensa con bonificaciones**, incentivando la precisión.                                                          | **Sensación de maestría** y fluidez.                                                            |
| **Enemigos únicos**    | Cada enemigo fuerza al jugador a **adaptar su estrategia** (ej: congelar a un ogro antes de que ataque).                                         | **Desafío táctico** y variedad.                                                                 |
| **Progresión permanente** | Desbloquear runas nuevas **motiva a seguir jugando** para probar combinaciones.                                                                   | **Curiosidad y sensación de crecimiento.**                                                     |

---
### **Estética (Experience)**
| Elemento               | Descripción                                                                                                                                                             |
|-------------------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Gráficos**            | Estilo **2D pixel art** con líneas limpias para las runas y sprites detallados para enemigos. Paleta de colores oscuros con runas brillantes.                          |
| **Feedback**            | - **Visual:** Runas brillan al completarse, enemigos parpadean al ser golpeados.                                                                                     |
| **Tono**                | **Oscuro pero esperanzador**, con un enfoque en la **superación personal** del protagonista.                                                                         |

---
### **Diagrama MDA:**

---
### **Relación con el Jugador:**
- **Para jugadores casuales:** La curva de aprendizaje es suave gracias al **modo práctica** y runas simples.
- **Para jugadores expertos:** La **profundidad estratégica** (combinaciones de runas, Flow, jefes) y el **modo experto** (1.2s por turno) ofrecen desafíos.
- **Recompensas intrínsecas:** La sensación de **mejorar en precisión** y descubrir lore.
- **Recompensas extrínsecas:** Desbloqueo de runas, puntuaciones altas y objetos coleccionables.

---
## **Tarea UD04**
---

## **Diseño del Nivel 1: "Las Ruinas del Umbral**
**Área:** Inframundo (Nivel 1-1)
**Tipo:** Lineal con bifurcaciones aleatorias (3 opciones por burbuja)

[Iniciar Nivel]

   ↓

[Burbuja 1] → (Batalla / Tienda / Evento)

   ↓

[Burbuja 2] → (Batalla / Tienda / Evento)

   ↓

[Burbuja 3] → (Batalla / Tienda / Evento)

   ↓

[Burbuja 4] → (Batalla / Tienda / Evento)

   ↓

[Burbuja 5] → (Batalla / Tienda / Evento)

   ↓
   
[Boss:]


### Objetivos
| **Tipo**         | **Descripción**                                                                                     |
|------------------|-----------------------------------------------------------------------------------------------------|
| **Principal**     | Completar 5 burbujas y derrotar al boss final.                                                     |

### Obstáculos
| **Tipo**               |
|------------------------|
| **Enemigos**           |
| **Trampas**            |
| **Eventos Aleatorios** |

### Elementos de Ambiente
| **Elemento**       | **Función**                                                                                         |
|--------------------|-----------------------------------------------------------------------------------------------------|
| Tabletas de piedra  | Desbloquean nuevas runas.                                                                          |
| Cofres              | Contienen almas u objetos.                                                                         |

---

## **Ejercicio 2: Características del Nivel**


### **1. Idea**
**Concepto:** Nivel introductorio que enseña mecánicas básicas (runas, tiempo) en ruinas del inframundo.
**Inspiración:** *Into the Breach* (cuadrícula) + *Darkest Dungeon* (presión).



### **2. Configuración**
   **Elemento**  | **Detalle**                     |
 |---------------|----------------------------------|
 | **Entorno**   | Inframundo, ruinas antiguas.     |
 | **Ubicación** | "Ruinas del Umbral" (primer círculo). |
 | **Temática**  | Oscuridad + runas brillantes.    |



### **3. Propósito**
- Enseñar mecánicas (dibujo de runas, tiempo).
- Introducir narrativa.
- Establecer tono: *presión + magia arcana*.



### **4. Características Clave**
 | **Categoría**  | **Detalle**                                                                 |
 |----------------|-----------------------------------------------------------------------------|
 | **Visual**     | Runas azules brillantes vs. fondo oscuro.                                   |
 | **Técnico**    | Detección de trazos precisa + barra de tiempo dinámica.                     |
 | **Jugabilidad**| 3 opciones por burbuja (batalla/tienda/evento).                             |

---
### **5. Referencias**
- **Arquitectura:** Arquitectura Gótica.
- **Iluminación:** *Blasphemous* (contraste luz/oscuridad).
- **Estilo:** *The Binding of Isaac* (sprites limpios).

### **6. Historia del Entorno**
- **Contexto:** Templo abandonado tras ritual fallido.
- **Detalles implícitos:** Runas grabadas, cadáveres de hechiceros.

### **7. Objetivos y Obstáculos**
 | **Elemento**  | **Detalle**                                                                 |
 |---------------|-----------------------------------------------------------------------------|
 | **Objetivos** | Completar 5 burbujas + derrotar boss.                                       |
 | **Obstáculos**| Esqueletos, sombras, trampas.                                               |

---
### **8. Puntos Focales**
- **Altar central** (práctica de runas).
- **Puerta del boss** (runas brillantes).
- **Zonas de niebla** (ocultan peligros).


### **10. Desarrollo Visual**
| **Elemento**  | **Detalle**                     |
|---------------|----------------------------------|
| **Paleta**    | Negro (#0A0A0A) + azul (#00FFFF).|
| **Iluminación**| Runas y antorchas (luz tenue).  |
| **Estilo**    | Pixel art 2D + partículas.      |


### **11. Listas de Trabajo**
**Activos:**
- Sprites: Luna, esqueleto, sombra, boss.
- Texturas: Suelo agrietado, niebla.
- Audio: SFX (runas, enemigos), MX (tema tenso).

**Producción:**
1. Boceto mapa.
2. Crear sprites.
3. Implementar mecánicas.
4. Añadir eventos.
5. Pruebas y ajustes.

---

## **Ejercicio 3: Referencias Visuales (Art Bible)**

### Inspiraciones
- **The binding od isaac**: Estilo artístico oscuro pixelart.
- **Darkest Dungeon**: Ambiente gótico y presión psicológica.

---

## **Ejercicio 4: Listado de Elementos**

### Assets a Desarrollar
| **Asset**               | **Tipo**       | **Descripción**                                                                                     |
|-------------------------|----------------|-----------------------------------------------------------------------------------------------------|
| Cuadrícula de runas 4x4 | Interfaz       | Brilla al activarse, puntos conectables.                                                            |
| Esqueleto               | Enemigo        | Ataque básico, movimiento de 1 casilla/turno.                                                       |
| Sombra                  | Enemigo        | Ataque basico, movimiento de 2 casillas/turno.                                                      |
| Tableta de piedra       | Objeto         | Desbloquean nuevas runas.                                                                           |
| Cofre                   | Objeto         | Contiene almas u objetos.                                                                           |

### Premios y Objetos
| **Premio**          | **Tipo**       | **Cuándo/Dónde**                                                                                    |
|---------------------|----------------|-----------------------------------------------------------------------------------------------------|
| Alma                | Moneda         | Derrotar enemigos o abrir cofres.                                                                   |
| Tiza Mágica         | Consumible     | Tienda/cofre; +1 segundo al tiempo del turno.                                                       |
| Pergamino de Runa   | Permanente     | Evento aleatorio; desbloquea una runa nueva.                                                        |



---

## **Ejercicio 5: Música y Sonido**

### Familias de Sonido
| **Familia** | **Ejemplo**                                                                                     |
|-------------|-------------------------------------------------------------------------------------------------|
| **DX**      | Diálogo de Luna (inicio del nivel).                                                             |
| **MX**      | Música de fondo: Tema oscuro (ej: *Dark Souls* ambient).                                        |
| **SFX**     | - Conectar puntos: *click* metálico.                                                            |
|             | - Runa completada: *chispazo*.                                                                  |
|             | - Enemigo derrotado: *crujido* de huesos.                                                       |
| **FOL**     | Sonido ambiental: Viento susurrando y runas zumbando.                                           |
| **BG**      | Reverberación en zonas con niebla o cerca de altares.                                           |

### Mapa de Sonidos
- **Altavoces globales**: Música (MX) y ambiente (FOL) en toda el área.
- **Fuentes puntuales**: SFX de runas/enemigos según posición del jugador.
- **Zonas de reverberación**: En áreas con niebla o cerca de altares.

---

# **UD06 - Plan de Lanzamiento, Pruebas y Negocio**

## **1. Plan de Pruebas (Quality Assurance)**
Para asegurar que la demo de "Las Ruinas del Umbral" sea estable y divertida, se establece la siguiente hoja de ruta:

### **Smoke Tests (Pruebas de Humo)**
*   **Arranque:** El ejecutable debe iniciar y cargar el menú principal en menos de 5 segundos.
*   **Ciclo de Juego (Core Loop):** El jugador debe poder moverse, dibujar una runa de fuego y derrotar a un esqueleto sin cierres inesperados.

### **Pruebas Unitarias y de Integración**
*   **Reconocimiento de Patrones:** Validar que el sistema de trazos acepte la runa con un margen de error del 15% en la posición de los puntos.
*   **Sincronización de Turnos:** Comprobar que el cronómetro bloquea el input del jugador exactamente al llegar a 0.0s.

### **Batería de Pruebas de Aceptación**
| ID | Prueba | Criterio de Aceptación |
|----|--------|------------------------|
| **T-01** | Límites del Tablero | Luna no puede moverse fuera de la cuadrícula de 5x5. |
| **T-02** | Feedback Visual | La runa debe cambiar de azul a blanco brillante al completarse correctamente. |
| **T-03** | IA de Enemigo | El esqueleto debe restar vida a Luna si termina su turno en una casilla adyacente. |
| **T-04** | Pantalla de Game Over | Al llegar a 0 de vida, el menú de reinicio debe aparecer sin solaparse con la UI de juego. |

### **Prueba A/B (Balanceo y Marketing)**
*   **Test A:** Tiempo de turno fijo de 2.0 segundos.
*   **Test B:** Tiempo de turno dinámico (empieza en 2.5s y se reduce a 1.5s si el jugador encadena combos correctos).
*   *Objetivo:* Determinar cuál genera mayor retención y sensación de "maestría".

---

## **2. Requerimientos Técnicos**

| Categoría | Especificación |
|-----------|----------------|
| **Plataformas Objetivo** | PC (Steam/Itch.io) y Dispositivos Móviles (Android/iOS). |
| **Motor de Juego** | **Unity 6** (Ideal para el sistema de partículas 2D y manejo de inputs táctiles). |
| **Lenguaje** | C# (Scripts de lógica de estados para enemigos y sistema de dibujo). |
| **Hardware Mínimo** | 4GB RAM, Procesador Dual Core 2.0GHz, GPU compatible con DirectX 11. |
| **Herramientas (IDE)** | Visual Studio 2022, Aseprite (Arte), FMOD (Audio). |
| **Sistema de Input** | **Touch** (Prioritario), Ratón (PC), y soporte opcional para Gamepad. |
| **Sistema de Guardado** | Local (formato JSON) para progreso de runas y puntuaciones. |

---

## **3. Monetización y Distribución**

### **Modelo de Negocio**
Se ha optado por un modelo **Premium (Pago único)** con un precio estimado de **9.99€**.
*   **Argumento:** Al ser un juego de habilidad y precisión, los micropagos de "pagar para ganar" arruinarían la experiencia. Los jugadores de Roguelites prefieren pagar por un producto completo y equilibrado.
*   **Contenido adicional:** Posibilidad de DLCs puramente cosméticos (nuevos efectos visuales para las runas o trajes para Luna).

### **Distribución y Soporte**
*   **Canales:** Steam, Epic Games Store y tiendas móviles oficiales.
*   **Plan de Parches:**
    1.  **Día 1:** Ajustes de rendimiento y corrección de bugs menores detectados en la beta.
    2.  **Mes 1:** Añadir el "Modo Práctica" (sin enemigos) para perfeccionar el dibujo.
    3.  **Trimestral:** Nuevos biomas y jefes finales para ampliar el "Endgame".

---

## **4. Producto Total y Marketing**

**Mercado Objetivo:** Jugadores de puzzles de acción y entusiastas de los Roguelites tácticos (público de juegos como *Into the Breach* o *Slay the Spire*).

### **Estrategia de Publicidad**
1.  **Marketing de Creadores:** Enviar versiones de prensa a streamers de "Juegos Indie de alta dificultad". El dibujo de runas en tiempo real es muy atractivo visualmente para el streaming.
2.  **TikTok / Reels:** Crear clips rápidos de "Jugadas Perfectas" o "Clutch Moments" donde se dibuje una runa compleja en el último milisegundo.
3.  **Steam Next Fest:** Publicar la demo gratuita durante el festival para acumular *Wishlists* antes del lanzamiento oficial.

---

## **5. Accesibilidad**

Para asegurar que **Rune Connect** sea disfrutable por todos:
*   **Asistencia de Trazado:** Opción para activar un "imán" de puntos que facilite el dibujo a personas con dificultades motoras finas.
*   **Modo de Alto Contraste:** Paleta de colores específica para distintos tipos de daltonismo, asegurando que las runas brillen claramente sobre el fondo.
*   **Control de Tiempo:** Opción de "Modo Accesible" que aumenta el tiempo por turno a 4.0s para reducir la barrera de entrada por velocidad de reacción.
*   **Feedback Dual:** Cada acción correcta emite un destello visual y un sonido distintivo, para que la información llegue tanto por vista como por oído.


