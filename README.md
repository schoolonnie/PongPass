# PongPass
# Overview

The game plays similar to pong, but with one major difference: 

Instead of trying to score on the opposite side, you try to keep the ball in play as long as possible.

The game can be played with 1 or 2 players.

The paddle and ball speed increase with your score, which increases as you hit the ball.

If your score hits 0, it's game over.

You can also influence the ball's movement by moving the paddle that last hit it until the ball reaches the middle of the screen.
This helps to grab modifiers.

Modifiers will appear as sort of temporary power-ups, but you may not like what they all do:

![Speed Up Image](assets/SpeedBoost.png)
 - Speeds the ball up on hit

![Slow Down Image](assets/SlowDown.png)
 - Slows the ball down on hit

![Multi Ball Image](assets/MultiBall.png)
 - Splits the ball into 2 on hit

![Double Points Image](assets/DoublePoints.png)
 - Speeds the ball up on hit

Walls may also appear to bounce the ball back.

Controls:
    Left Paddle: W,S or Left-Stick on gamepad
    Right Paddle: Up Arrow, Down Arrow or Right-Stick on gamepad

I wrote this game in a quick 2-week sprint to test some MonoGame usage knowledge.

[Software Demo Video](https://drive.google.com/file/d/1GuPolLQJyp-giJdVbEYGQsj6Woxr2wcu/view?usp=sharing)

# Development Environment

Written in VSCode

Using:
- C#
- MonoGame
- Gum.MonoGame

# Useful Websites

* [MonoGame 2D Game Tutorial](https://docs.monogame.net/articles/tutorials/building_2d_games/index.html)
* [MonoGame Documentation Hub](https://docs.monogame.net/articles/index.html)

# Future Work

* More Modifiers
* Rebalance base stats
* Shader effects