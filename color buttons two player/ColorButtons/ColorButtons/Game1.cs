using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace ColorButtons
{
    /// <summary>
    /// This is the main type for your game
    /// </summary>
    public class Game1 : Microsoft.Xna.Framework.Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        // Game Data
        GamePadState gamePad1;
        GamePadState gamePad2;
        Color backColor;
        byte redIntensity = 0;
        byte greenIntensity = 0;
        byte blueIntensity = 0;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// all content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            // Allows the game to exit
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                this.Exit();


            backColor = new Color(redIntensity,
                                  greenIntensity,
                                  blueIntensity);

            gamePad1 = GamePad.GetState(PlayerIndex.One);
            gamePad2 = GamePad.GetState(PlayerIndex.Two);

            if (gamePad1.IsConnected)
            {
                if (gamePad1.Buttons.A == ButtonState.Pressed)
                {
                    GamePad.SetVibration(PlayerIndex.Two, 1, 1);
                }
                else
                {
                    GamePad.SetVibration(PlayerIndex.Two, 0, 0);
                }
               
                if (gamePad1.Buttons.B == ButtonState.Pressed)
                {
                    GamePad.SetVibration(PlayerIndex.Two, 0, 1);
                }
                if (gamePad1.Buttons.X == ButtonState.Pressed)
                {
                    GamePad.SetVibration(PlayerIndex.Two, 1, 0);
                }

                float vibration;
                vibration = (float)greenIntensity / 255;
                GamePad.SetVibration(PlayerIndex.One, vibration, vibration);
            }

            

            if (gamePad2.IsConnected)
            {
                if (gamePad2.Buttons.A == ButtonState.Pressed)
                {
                    GamePad.SetVibration(PlayerIndex.One, 1, 1);
                }
                else
                {
                    GamePad.SetVibration(PlayerIndex.Two, 0, 0);
                }

                if (gamePad2.Buttons.B == ButtonState.Pressed)
                {
                    GamePad.SetVibration(PlayerIndex.One, 0, 1);
                }
                if (gamePad2.Buttons.X == ButtonState.Pressed)
                {
                    GamePad.SetVibration(PlayerIndex.One, 1, 0);
                }
                
                base.Update(gameTime);
            }
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            graphics.GraphicsDevice.Clear(backColor); 

            base.Draw(gameTime);
        }
    }
}
