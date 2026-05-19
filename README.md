# 🔮 RunneC Connect (Prototipo)

Un videojuego de estrategia y táctica por turnos en 2D desarrollado en **Unity**. El núcleo del juego combina el movimiento estratégico sobre una cuadrícula con un sistema de lanzamiento de hechizos basado en el dibujo de patrones geométricos en un menú.

---

## 🎮 Controles del Juego

El juego cuenta con un sistema de control híbrido que combina teclado para el control general y ratón para la gestión mágica:

* **`W` `A` `S` `D**` – **Movimiento del Jugador:** Mueve al personaje una celda en la dirección seleccionada (siempre que el `GameManager` valide que la casilla de destino está libre).
* **`Q`** – **Menú de Hechizos:** Abre y cierra la interfaz del tablero $4\times4$ (`PatternLock`) para empezar a trazar un hechizo.
* **`Clic Izquierdo (Mantener y Arrastrar)`** – **Trazar Hechizo:** Con el menú abierto, conecta los nodos del panel táctico para registrar la combinación rítmica o geométrica.

---

## ⚡ Sistema de Hechizos (Cómo funciona)

El sistema de magia premia la memoria y la velocidad del jugador mediante un flujo de validación en tiempo real:

1. **Apertura:** Al pulsar **`Q`**, el tiempo de juego se gestiona estratégicamente y se despliega la interfaz de nodos.
2. **Dibujo de Patrón:** El jugador arrastra el ratón sobre los nodos de la cuadrícula. Cada nodo tocado genera una coordenada relativa.
3. **Conversión a String:** Al soltar el clic, el sistema traduce los nodos conectados en una cadena de texto única (ej. `"(0,0);(-1,1);(0,1);(1,1);(0,2)"`).
4. **Fábrica de Magia (`SpellFactory`):** Esta cadena se evalúa en un diccionario o estructura `switch`. Si el patrón coincide con una receta mágica, se instancia su comando correspondiente (`ISpellCommand`).
5. **Ejecución:** El hechizo altera el estado del juego de inmediato (ej. el hechizo `Heal` lee la vida actual y máxima del jugador para sanarlo sin sobrecurar).

---

## 🛠️ Arquitectura del Código General

El proyecto sigue un enfoque **orientado a datos y desacoplado por componentes**, delegando las responsabilidades de forma estricta para evitar scripts sobrecargados:

```
[ Input del Jugador ] 
         │
         ▼
  [ TurnManager ] ───(Gestiona el tiempo real mediante un Slider)
         │
         ▼  (Si es turno del jugador y la casilla está libre)
  [ GameManager ] ───(Valida reglas globales) ───► [ GridManager ] (Matriz lógica de celdas)
         │
         ▼  (Al morir una entidad)
  [ GridManager ] ───(Libera la celda y actualiza los gráficos del Tilemap)

```

### Componentes Clave:

* **`Entity` (Clase Base Abstracta):** Controla las estadísticas fundamentales (coordenadas `x, y`, `currentHealth`, `maxHealth`). Detecta automáticamente si es el `Player` o un `Enemy` y se encarga de liberar su posición en el `GridManager` en su método `Die()` al ser derrotada.
* **`GridManager`:** Es el mapa del mundo. Mantiene una matriz bidimensional de celdas (`CellType`) y ofrece métodos como `GetValidSpawnPositions` para buscar de forma inteligente lugares seguros donde aparezcan entidades sin pisar obstáculos.
* **`TurnManager`:** Controla el ciclo vital del combate por turnos a través de corrutinas (`PlayerTurnSequence` y `EnemyTurnSequence`). Utiliza un **Slider dinámico** en la interfaz que se vacía en tiempo real y cambia de color (Verde/Rojo/Gris) según el peligro y el turno activo para evitar bloqueos de la colección de enemigos.
* **`EnemySpawner`:** Un componente automatizado que consulta al mapa de datos las posiciones libres alejadas del jugador para instanciar amenazas de forma segura y limpia en la cuadrícula al término de los turnos de la IA.

Aquí tienes el contenido complementario estructurado y listo para integrarse directamente en tu archivo **README.md**. Estos apartados explican de manera clara la arquitectura avanzada de datos que has diseñado utilizando las herramientas nativas del motor.

---

## 🤖 Arquitectura Polimórfica de Enemigos

Para evitar la creación de decenas de scripts individuales para cada variación de enemigo, el sistema implementa el **Patrón Estrategia (Strategy Pattern)** combinado con contenedores de datos modulares.

Esto permite definir el comportamiento de la Inteligencia Artificial de forma dinámica desde el propio inspector de Unity sin tocar una sola línea de código.

### Componentes del Sistema:

* **`EnemyData` (ScriptableObject):** Almacena la configuración base (nombre, salud máxima, rango de movimiento) y actúa como contenedor de las estrategias utilizando el atributo `[SerializeReference]`.
* **Interfaces de Comportamiento (`IMovementStrategy` e `IAttackStrategy`):** Contratos lógicos puros basados en polimorfismo. Cualquier lógica nueva de movimiento o ataque (ej. *Caminar en Diagonal*, *Disparar a Distancia*) solo necesita implementar su respectiva interfaz mediante el método `Execute()`.
* **`EnemyDataEditor` (Custom Editor):** Una extensión del inspector que utiliza **Reflexión de C#** para escanear el proyecto en tiempo real. Busca de manera automática todas las clases lógicas que hereden de las interfaces y genera menús desplegables (`EditorGUILayout.Popup`) para instanciarlas e inyectarlas al contenedor instantáneamente.

---

## 🗺️ Diseño de Mapas Basado en Datos (`GridData`)

La generación y el diseño de niveles no dependen de escenas estáticas precargadas, sino de un sistema de persistencia ligera a través de contenedores de datos en disco.

### Componentes de Configuración:

* **`GridData` (ScriptableObject):** Guarda el diseño lógico y las dimensiones del tablero táctico.


* **`GridDataEditor` (Herramienta de Edición Visual):** Un editor personalizado. Transforma el inspector plano en una matriz de botones interactivos pintados con texturas generadas proceduralmente en base al enumerado `CellType`.

### Paleta de Colores de la Vista Previa:

| Color | Tipo de Celda (`CellType`) | Comportamiento en el Juego |
| --- | --- | --- |
| ⬜ **Gris Claro** | `EMPTY` | Zona transitable libre de obstáculos. |
| ⬛ **Gris Oscuro** | `OBSTACLE` | Bloquea la línea de visión y el paso de entidades. |
| 🟦 **Azul** | `HOLE` | Vacío en el escenario; impide el movimiento terrestre. |
| 🟥 **Rojo** | `ENEMY` | Punto de aparición inicial para las fuerzas enemigas. |
| 🟩 **Verde** | `PLAYER` | Punto de inicio para el personaje controlado. |

Al hacer clic sobre cualquier celda de la vista previa del inspector, el editor cicla entre los estados de manera circular y marca el archivo como modificado (`EditorUtility.SetDirty`), permitiendo "dibujar" el diseño estructural del puzle táctico antes de arrancar el juego.