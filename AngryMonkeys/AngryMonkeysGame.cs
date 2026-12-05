using System;
using GameLib.Engine;
using GameLib.Physics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace AngryMonkeys;

public class AngryMonkeysGame() : Core("AngryMonkeys", 1700, 950)
{
    protected override void Initialize()
    {
        base.Initialize();
        ClearColor = new Color(81, 168, 90);
        
        CreateBackground();
        CreateGround();

        CreateShootableObstacles();
        CreateMonkeyCannon();
    }

    private static void CreateBackground()
    {
        var backgroundTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("background")).WithScale(1.7f).WithCenterOffset(new Vector2(0, -150)).Build(),
        ]);
        backgroundTemplate.Instantiate(new Vector2(Graphics.GraphicsDevice.Viewport.Width / 2, Graphics.GraphicsDevice.Viewport.Height / 2));
    }
    
    private static void CreateGround()
    {
        var groundTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementWood012")).WithScale(8.5f).Build(),
            new BoxCollider(1870, 595)
        ]);
        groundTemplate.Instantiate(new Vector2((float)Graphics.GraphicsDevice.Viewport.Width / 2, Graphics.GraphicsDevice.Viewport.Height + 100));
    }

    private void CreateShootableObstacles()
    {
        var woodObstacleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementWood016")).Build(),
            new RigidBody(20f),
            new BoxCollider(70, 140f)
        ]);
        var stoneObstacleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementStone017")).Build(),
            new RigidBody(40f),
            new BoxCollider(70, 140f)
        ]);
        var alienPinkTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Aliens/alienPink_round")).WithScale(0.8f).Build(),
            new RigidBody(6f),
            new CircleCollider(28)
        ]);
        var woodenTriangleTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Environment/elementWood054")).Build(),
            new RigidBody(10f),
            new TriangleCollider(new Vector2(-70, 35), new Vector2(0, -35), new Vector2(70, 35))
        ]);

        var baseY = Graphics.GraphicsDevice.Viewport.Height - 260;
        //
        // woodObstacleTemplate.Instantiate(new Vector2(1000, baseY), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1140, baseY), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1280, baseY), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1070, baseY - 70), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1210, baseY - 70), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 140), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 210), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 280), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 350), MathHelper.ToRadians(90f));
        // woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 420), MathHelper.ToRadians(90f));
        //
        // woodObstacleTemplate.Instantiate(new Vector2(1400, baseY - 50), MathHelper.ToRadians(60f));
        
        stoneObstacleTemplate.Instantiate(new Vector2(1000, baseY));
        stoneObstacleTemplate.Instantiate(new Vector2(1140, baseY));
        stoneObstacleTemplate.Instantiate(new Vector2(1280, baseY));
        stoneObstacleTemplate.Instantiate(new Vector2(1420, baseY));
        
        woodObstacleTemplate.Instantiate(new Vector2(1070, baseY - 105), MathHelper.ToRadians(90));
        stoneObstacleTemplate.Instantiate(new Vector2(1210, baseY - 105), MathHelper.ToRadians(90));
        woodObstacleTemplate.Instantiate(new Vector2(1350, baseY - 105), MathHelper.ToRadians(90));
        
        woodObstacleTemplate.Instantiate(new Vector2(1070, baseY - 210));
        woodObstacleTemplate.Instantiate(new Vector2(1210, baseY - 210));
        woodObstacleTemplate.Instantiate(new Vector2(1350, baseY - 210));
        
        woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 315), MathHelper.ToRadians(90));
        woodObstacleTemplate.Instantiate(new Vector2(1280, baseY - 315), MathHelper.ToRadians(90));
        
        woodObstacleTemplate.Instantiate(new Vector2(1140, baseY - 420));
        woodObstacleTemplate.Instantiate(new Vector2(1280, baseY - 420));

        alienPinkTemplate.Instantiate(new Vector2(1140, baseY - 210));
        alienPinkTemplate.Instantiate(new Vector2(1280, baseY - 210));

        woodenTriangleTemplate.Instantiate(new Vector2(1210, baseY - 525));
    }
    
    private void CreateMonkeyCannon()
    {
        var flyingMonkeyTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Monkey")).WithScale(0.2f).Build(),
            new RigidBody(50f),
            new CircleCollider(26f)
        ]); 
        var monkeyTemplate = new GameObject.Template([
            new SpriteRenderer.Builder(Content.Load<Texture2D>("Monkey")).WithScale(0.2f).Build(),
            new MonkeyController(Content, flyingMonkeyTemplate)
        ]);
        monkeyTemplate.Instantiate(new Vector2(200, Graphics.GraphicsDevice.Viewport.Height - 500));
    }
}