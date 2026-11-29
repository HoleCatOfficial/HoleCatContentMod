using BreadLibrary.Core.Graphics.Particles;
using BreadLibrary.Core.Graphics.Pixelation;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using OpusLib;
using Terraria;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace DestroyerTest.Content.Particles
{
    public class Snowflake : BaseParticle<HallowedPallStar>
    {
        int Lifetime = 0;
        int MaxLifetime = 120;
        Vector2 position;
        Vector2 velocity;
        Color color;
        float scale;
        float rotation;
        int variant = 0;

        public void Initialize(Vector2 Position, Vector2 Velocity, Color Color, float Scale)
        {
            this.position = Position;
            this.velocity = Velocity;
            this.color = Color;
            this.scale = Scale;
            this.variant = Main.rand.Next(3);
        }

        float LifetimeCompletion => (float)Lifetime / MaxLifetime;
        public override void Update(ref ParticleRendererSettings settings)
        {
            Lifetime++;
            position += velocity;
            velocity *= 0.99f;
            if (velocity.X > 0)
            {
                rotation += 0.07f;
            }
            if (velocity.X < 0)
            {
                rotation -= 0.07f;
            }
            if (LifetimeCompletion > 0.6f)
            {
                color *= 0.85f;
                scale *= 0.85f;
            }

            if (Lifetime > MaxLifetime)
            {
                ShouldBeRemovedFromRenderer = true;
            }
        }

        public override PixelLayer DefaultPixelLayer => PixelLayer.AboveProjectiles;

        public override void Draw(ref ParticleRendererSettings settings, SpriteBatch spriteBatch)
        {
            Texture2D texture = ModContent.Request<Texture2D>("DestroyerTest/Content/Particles/Snowflake").Value;
            int height = 38;
            Rectangle Frame = new Rectangle(0, height * variant, texture.Width, height);

            Vector2 origin = Frame.Size() / 2f;

            Opus.StartSpriteBatchWithBlending(spriteBatch, BlendState.AlphaBlend, SpriteSortMode.Immediate);

            spriteBatch.Draw(texture, position - Main.screenPosition, Frame, color, rotation, origin, scale, SpriteEffects.None, 0f);

            Opus.ReturnToDefaultDrawing(spriteBatch);
        }
    }
}