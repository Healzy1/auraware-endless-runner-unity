# AuraWare — Endless Runner 2D Cross-Platform (Unity 6 · C# · PC & Mobile)

Jogo arcade 2D do gênero *endless runner* desenvolvido em **Unity 6 (`6000.0.60f1`) + C#**, projetado para rodar tanto em **PC (teclado)** quanto em **Mobile (Android/iOS por toque)**, com foco em performance de runtime (**Object Pooling**), arquitetura orientada a eventos em C#, feedback visual/sonoro e fluxo completo de interface.

> **Contexto do Projeto:** Desenvolvido como um **MVP funcional em apenas 1 semana** para uma disciplina de **Empreendedorismo** da graduação, na qual a equipe decidiu propor um produto de *gamedev*. O gênero *endless runner 2D* foi escolhido estrategicamente pelo escopo enxuto, permitindo entregar um protótipo completo, jogável em PC/Mobile e integrado com fluxo de monetização (`Unity Ads`) dentro do prazo curto.  
> **Meu Papel & Créditos:** Minha atuação neste projeto foi **exclusivamente programação C# e desenvolvimento/integração na Unity** (Object Pooling para obstáculos e efeitos, progressão de dificuldade, física e controles PC/Mobile, eventos C#, integração de animações, UI, áudio e Unity Ads). **Não fui responsável pela arte 2D nem pela trilha sonora** — veja os créditos completos abaixo.

---

## Capturas de Gameplay (Full HD · 1920×1080)

| Menu Inicial — Hall of the Seraph | Gameplay — Salto e Rastreamento Ocular |
| :---: | :---: |
| ![Menu Inicial](screenshots/menu.png) | ![Gameplay Jump](screenshots/gameplay_jump.png) |

| Gameplay — Slide com Ghost Trail | Tela de Game Over & Pontuação Final |
| :---: | :---: |
| ![Gameplay Slide](screenshots/gameplay_slide.png) | ![Game Over](screenshots/gameover.png) |

---

## Visão Geral e Loop de Gameplay

Em **AuraWare**, o jogador avança continuamente acumulando **Aura** (pontuação/distância) enquanto desvia de obstáculos aéreos e terrestres em ritmo progressivamente mais rápido:

1. **Progressão Dinâmica de Dificuldade (`GameManager`)**: a velocidade (`speedMultiplier`) cresce continuamente durante a partida, reduzindo gradualmente o intervalo entre spawns de obstáculos até o limite configurado (`maxDifficultyMultiplier`).
2. **Movimentação Responsiva (`PlayerMovement`)**:
   - **Pulo** quando está no chão (`isGrounded`), com suporte a física 2D (`Rigidbody2D`) e feedback sonoro.
   - **Slide (agachar/deslizar)** com duração máxima controlada (`maxSlideDuration`) e trava contra reativação acidental (`_slideForcedStop`), gerando rastro visual dinâmico (**Ghost Trail** via `GhostEffect` / `GhostFade`).
3. **Elementos Atmosféricos e Feedback Visual**:
   - Parallax de camadas (`Parallax.cs`) e gerador contínuo de nuvens (`CloudSpawner` / `CloudMover`).
   - Olho do serafim ao fundo acompanhando dinamicamente a posição do jogador (`AngelEyeTracker`).
   - Tutorial inicial de controles integrado à primeira interação (`ControlsTutorial`).
4. **Fluxo Completo de Sessão**: Menu Inicial (`MainMenu.unity`), Pausa (`ESC`), botão de alternância de áudio (`ToggleSoundUI` + `SoundManager`), painel de Game Over com pontuação final + **High Score**, e sistema opcional de **Revive** (1 por corrida, integrado a callbacks de `AdsManager`).

---

## Controles (PC & Mobile)

O script `PlayerMovement.cs` separa explicitamente os inputs por plataforma com diretivas de compilação (`#if UNITY_EDITOR || UNITY_STANDALONE` e `#if UNITY_ANDROID || UNITY_IOS`):

| Ação | PC (Teclado) | Mobile (Android / iOS) |
| :--- | :--- | :--- |
| Pular | `Espaço` (`Jump`) | Toque na **metade direita** da tela |
| Deslizar (Slide) | Segurar `Shift Esquerdo` | Segurar na **metade esquerda** da tela |
| Pausar | `ESC` | Botão de Pausa na HUD |

---

## Decisões Técnicas e Arquitetura C#

- **Object Pooling (`GameManager.cs`)**: pré-instancia pools de obstáculos (`List<GameObject>[] pools`) na inicialização para evitar `Instantiate`/`Destroy` contínuos e eliminar picos de Garbage Collector em dispositivos mobile.
- **Comunicação Desacoplada por Eventos (`PlayerMovement.cs`)**: expõe `public static event Action<bool, bool> OnPlayerStateChanged` (`isGrounded`, `isSliding`), permitindo que animações, efeitos e sistemas externos reajam sem acoplamento rígido.
- **Singleton & Persistência de Áudio/Ads**: `GameManager`, `SoundManager` e `AdsManager` organizados com ciclo de vida controlado e callbacks assíncronos (`IUnityAdsInitializationListener`, `IUnityAdsLoadListener`, `IUnityAdsShowListener`).

### Principais Scripts (`Assets/` e `Assets/Scripts/`)

| Script | Responsabilidade |
| :--- | :--- |
| `GameManager.cs` | Object Pooling de obstáculos, progressão de dificuldade, cálculo de Aura/distância e HUD de pontuação. |
| `PlayerMovement.cs` | Lógica de pulo, slide temporizado, input multiplataforma (PC + Touch), eventos de estado, Game Over e Revive. |
| `GhostEffect.cs` / `GhostFade.cs` | Geração e desvanecimento do efeito visual de rastro durante o slide. |
| `SpawnObjectScript.cs` | Comportamento e retorno ao pool dos obstáculos em movimento. |
| `AngelEyeTracker.cs` | Rastreamento dinâmico da posição do jogador pelo olho do personagem de fundo. |
| `Parallax.cs` / `CloudSpawner.cs` / `CloudMover.cs` | Profundidade visual e movimentação contínua do cenário 2D. |
| `ControlsTutorial.cs` | Exibição e encerramento do tutorial inicial ao primeiro comando (teclado ou toque). |
| `SoundManager.cs` / `Scripts/ToggleSoundUI.cs` | Reprodução de música/efeitos e controle de mute na interface. |
| `MainMenuManager.cs` / `Scripts/MenuController.cs` / `Scripts/PauseMenu.cs` / `GameOverButtons.cs` | Navegação entre cenas, pausa, reinício e botões de Game Over. |
| `AdsManager.cs` | Integração com Unity Ads (Interstitial por contagem de derrotas, Rewarded para Revive/recompensa e Banner com refresh). |

---

## Como Abrir e Rodar

1. Clone o repositório:
   ```bash
   git clone https://github.com/Healzy1/auraware-endless-runner-unity.git
   ```
2. Abra a pasta no **Unity Hub** usando **Unity `6000.0.60f1`** (Unity 6).
3. Abra a cena `Assets/Scenes/MainMenu.unity` (fluxo completo) ou `Assets/Scenes/GameScene.unity` (direto na partida).
4. Clique em **Play**.

---

## Stack Técnica
- **Engine:** Unity `6000.0.60f1` (Unity 6 · 2D)
- **Linguagem:** C#
- **Recursos:** Rigidbody2D, Object Pooling, C# Events (`Action`), Multiplataforma PC/Mobile Touch, uGUI, TextMeshPro, Unity Ads SDK

---

## Créditos
- **Programação C# e Desenvolvimento Unity:** `Healzy1` ([Portfólio](https://healzy1.github.io/portfolio-unity/) · [GitHub](https://github.com/Healzy1))
- **Arte 2D e Direção Visual:** [Guilherme Henrique A.X.O](https://www.linkedin.com/in/guilherme-henrique-a-x-o-025ba73b9/) (Discord: `@minatsu_ka`)
- **Música / Trilha Sonora:** `@mybladeistrue` (Discord)
