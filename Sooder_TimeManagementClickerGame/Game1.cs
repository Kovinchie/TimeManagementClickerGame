using System.Diagnostics;
using System.Drawing;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Sooder_TimeManagementClickerGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Texture2D _clock;
        private Texture2D _clockHand;
        private Texture2D _clockSmallHand;

        private Texture2D _scoreText;
        private Texture2D _control;
        private Texture2D _backround;
        private Texture2D _title;

        private SpriteFont _font;
        private string _debug;

        private KeyboardState _keyboardState;
        private bool _gameStarted;
        private int _score;
        private bool _CanIncrease; // toggle switch for increase by one

        private int _timeTillEnd;
        private int _time;
        private int _totalTimer;
        private bool _gameEnd;

        private float _handRotation;
        private float _bigHandIncrease; // this will change the roation of the hand rotation admount
        private float _smallHandIncrease;

        // ui
        private float _transparency;

        private int _clockX;
        private int _clockY;
        private float _clockSize;
        private float _clockBigSize;
        private float _clockSmallSize;

        

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 400;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            _clock = Content.Load<Texture2D>("Clock");
            _clockHand = Content.Load<Texture2D>("SooderClockHand");
            _clockSmallHand = Content.Load<Texture2D>("ClockSmallHand");

            _control = Content.Load<Texture2D>("Controls");
            _backround = Content.Load<Texture2D>("Sooderbackround");
            _title = Content.Load<Texture2D>("Title");
            _scoreText = Content.Load<Texture2D>("Scocetext");

            _gameStarted = false;

            _font = Content.Load<SpriteFont>("GameFont");
            _debug = "";

            _score = 0;
            _timeTillEnd = 100;
            _CanIncrease = false;

            _bigHandIncrease = 0f;
            _smallHandIncrease = 0f;

            _clockX = 400;
            _clockY = 150;
            _clockBigSize = 0.8f;
            _clockSmallSize = 0.7f;
            _clockSize = _clockBigSize;

            _transparency = 1f;


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            _keyboardState = Keyboard.GetState();

            if (!_gameStarted)
            {
                if (_keyboardState.IsKeyDown(Keys.Space))
                {
                    _gameStarted = true;
                }
            }

            if (_gameStarted)
            {
                //Gameplay code
                if (_keyboardState.IsKeyDown(Keys.Space)) // toggle switch from increase by one on when press set true
                {
                    _CanIncrease = true;
                    _clockSize = _clockBigSize;
                }
                if (_keyboardState.IsKeyUp(Keys.Space) && _CanIncrease == true)
                {
                    _score++;
                    _CanIncrease = false;
                    _clockSize = _clockSmallSize;
                }
                _bigHandIncrease = -6f * _score; // each score increase the hand rotation by 6 degrees
                _smallHandIncrease = 0.025f * _score; // each score increase the small hand rotation by 0.5 degrees

                //TIMER
                _totalTimer += gameTime.ElapsedGameTime.Milliseconds;
                _time = _timeTillEnd - (_totalTimer / 1000);
                if (_time <= 0)
                {
                    _gameEnd = true;
                    _gameStarted = false;
                }
            }


            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.CornflowerBlue);
            

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(_backround, new Vector2(0, 0), Microsoft.Xna.Framework.Color.White);
            if (!_gameStarted) // title
            {
                _spriteBatch.Draw(_title, new Vector2(100, 50), Microsoft.Xna.Framework.Color.White);
            }
            if (_gameStarted) // gameplay
            {
                _spriteBatch.Draw(_scoreText, new Vector2(10, 10), Microsoft.Xna.Framework.Color.White);
                _spriteBatch.DrawString(_font, "" + _score, new Vector2(230, 15), Microsoft.Xna.Framework.Color.White);
                _spriteBatch.DrawString(_font, "Time : " + _time, new Vector2(530, 320), Microsoft.Xna.Framework.Color.White);

                _spriteBatch.Draw( // CONTROL
                        _control,                                               //texture
                        new Vector2(400,300),                                   //set the star position
                        null,                                                   //the rect
                        Microsoft.Xna.Framework.Color.Transparent,                                            //set colour and transparency
                        0,                                                      //set rotation
                        new Vector2(_control.Width / 2, _control.Height / 2),   //orgin point
                        new Vector2(1,1),                                       //set scale (same number 2x)
                        SpriteEffects.None,                                     //spriteeffects
                        0f);
                _spriteBatch.Draw( // CLOCK
                        _clock,                                                 //texture
                        new Vector2(_clockX, _clockY),                          //set the star position
                        null,                                                   //the rect
                        Microsoft.Xna.Framework.Color.White,                                            //set colour and transparency
                        0,                                                      //set rotation
                        new Vector2(_clockHand.Width / 2, _clockHand.Height / 2),//orgin point
                        new Vector2(_clockSize, _clockSize),                    //set scale (same number 2x)
                        SpriteEffects.None,                                     //spriteeffects
                        0f);
                _spriteBatch.Draw( // SMALL HAND
                        _clockSmallHand,                                        //texture
                        new Vector2(_clockX, _clockY),                          //set the star position
                        null,                                                   //the rect
                        Microsoft.Xna.Framework.Color.White,                                            //set colour and transparency
                        (_smallHandIncrease),                                   //set rotation
                        new Vector2(_clockHand.Width / 2, _clockHand.Height / 2),//orgin point
                        new Vector2(_clockSize, _clockSize),                    //set scale (same number 2x)
                        SpriteEffects.None,                                     //spriteeffects
                        0f);

                _spriteBatch.Draw( // BIG HAND
                        _clockHand,                                             //texture
                        new Vector2(_clockX, _clockY),                          //set the star position
                        null,                                                   //the rect
                        Microsoft.Xna.Framework.Color.White,                                            //set colour and transparency
                        (_bigHandIncrease),                                     //set rotation
                        new Vector2(_clockHand.Width / 2, _clockHand.Height / 2),//orgin point
                        new Vector2(_clockSize, _clockSize),                    //set scale (same number 2x)
                        SpriteEffects.None,                                     //spriteeffects
                        0f);                                                    //layber depth
            }

            if (_gameEnd)
            {
                // draw score screen
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
