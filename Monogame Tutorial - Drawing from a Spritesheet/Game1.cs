using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Monogame_Tutorial___Drawing_from_a_Spritesheet
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        List<Rectangle> barriers;

        int rows, columns;
        int frame; // The frame number (column) in the sequence to draw
        int frames; // The number of frames for each direction, usually the same as columns
        int directionRow; // The row number containing the frames for the current direction
        int leftRow, rightRow, upRow, downRow; // Row number of directional set of frames
        int width; // The width of each frame
        int height; // The height of each frame

        float speed; // How fast the character sprite will travel
        float time; // Used to store elasped time
        float frameSpeed; // Sets how fast player frames transition

        Vector2 playerLocation; // Stored the location of the players collision sprite
        Vector2 playerDirection; // The directional vector of the player

        Rectangle playerCollisionRect, playerDrawRect;
        Rectangle window;

        Texture2D rectangleTexture;
        Texture2D characterSpritesheet;

        KeyboardState keyboardState;

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0,0,800,500);
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.ApplyChanges();

            barriers = new List<Rectangle>();
            barriers.Add(new Rectangle(100,100,30,150));
            barriers.Add(new Rectangle(10,400,300,30));
            barriers.Add(new Rectangle(400,200,200,30));
            barriers.Add(new Rectangle(700,450,30,100));
            speed = 1.5f;

            // Below is the code to set up the spritesheet
            columns = 4;
            rows = 4;
            downRow = 0;
            leftRow = 1;
            rightRow = 2;
            upRow = 3;

            playerLocation = new Vector2(20,20);
            //playerCollisionRect = new Rectangle(34,32,33,49);
            playerDrawRect = new Rectangle(20,32,64,64);
            UpdatePlayerRects();

            time = 0.0f;
            frameSpeed = 0.08f; // Sets how fast the frames are cycled through 
            frames = 9;
            frame = 0;

            base.Initialize();
            directionRow = downRow; // Start the player facing down
            width = characterSpritesheet.Width / columns; // The width of the sprite that is drawn on screen
            height = characterSpritesheet.Height / rows; // The height of the sprite that is drawn on screen

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            rectangleTexture = Content.Load<Texture2D>("Images/rectangle");
            characterSpritesheet = Content.Load<Texture2D>("Images/player_hat_spritesheet");

        }

        protected override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            time += (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            // Makes the player move when they press the movement keys
            SetPlayerDirection();
            playerLocation += playerDirection * speed;
            UpdatePlayerRects();

            if (time > frameSpeed && playerDirection != Vector2.Zero)
            {
                time = 0f;
                frame += 1;
                if (frame >= frames)
                    frame = 0;
            }

            foreach (Rectangle barrier in barriers)
                if (playerCollisionRect.Intersects(barrier))
                {
                    playerLocation -= playerDirection * speed;
                    UpdatePlayerRects();
                }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            foreach (Rectangle barrier in barriers)
                _spriteBatch.Draw(rectangleTexture, barrier, Color.Black);

            _spriteBatch.Draw(rectangleTexture, playerCollisionRect, Color.Black * 0.3f);
            _spriteBatch.Draw(characterSpritesheet, playerDrawRect, new Rectangle(frame * width, directionRow * height,width,height), Color.White);

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        public void UpdatePlayerRects()
        {
            // Updates the location of the gray box and the player
            playerCollisionRect.Location = playerLocation.ToPoint();
            playerDrawRect.X = playerCollisionRect.X - 15;
            playerDrawRect.Y = playerCollisionRect.Y - 15;
        }

        public void SetPlayerDirection()
        {
            playerDirection = Vector2.Zero;

            // Player Movement
            if (keyboardState.IsKeyDown(Keys.A))
                playerDirection.X += -1;
            if (keyboardState.IsKeyDown(Keys.D))
                playerDirection.X += 1;
            if (keyboardState.IsKeyDown(Keys.W))
                playerDirection.Y += -1;
            if (keyboardState.IsKeyDown(Keys.S))
                playerDirection.Y += 1;

            // Sets the direction of sprite is displayed on screen based on the players movement
            if (playerDirection != Vector2.Zero)
            {
                playerDirection.Normalize();
                if (playerDirection.X < 0)
                    directionRow = leftRow;
                else if (playerDirection.X > 0)
                    directionRow = rightRow;
                else if (playerDirection.Y < 0)
                    directionRow = upRow;
                else
                    directionRow = downRow;
            }
            else
                frame = 0;
        }

    }
}
