using UnityEngine;

namespace GrowUnity.Scripts.Core
{
    public static class GameConstants
    {
        #region World Dimensions
        
        public const int GRID_WIDTH = 128;
        public const int GRID_HEIGHT = 128;
        
        #endregion
        
        #region Tile Specifications
        
        public const int TILE_PIXEL_SIZE = 32;
        public const float TILE_WORLD_SIZE = 1.0f;
        public const int PIXELS_PER_UNIT = 32;
        
        #endregion
        
        #region Player Settings
        
        public const float PLAYER_MOVE_SPEED = 5.0f;
        public const float PLAYER_JUMP_FORCE = 7.0f;
        public const float PLAYER_GRAVITY_SCALE = 1.0f;
        public static readonly Vector2 PLAYER_START_POS = new Vector2(64, 64);
        
        #endregion
        
        #region Camera Settings
        
        public const float CAMERA_SIZE = 10.0f;
        public const float CAMERA_SMOOTH_SPEED = 5.0f;
        
        #endregion
        
        #region Physics Settings
        
        public const float MOVE_SMOOTH_TIME = 0.1f;
        public const float GROUND_CHECK_DISTANCE = 0.1f;
        public const float COYOTE_TIME = 0.1f;
        public const float JUMP_BUFFER_TIME = 0.1f;
        
        #endregion
        
        #region Layers
        
        public const int LAYER_DEFAULT = 0;
        public const int LAYER_UI = 5;
        public const int LAYER_PLAYER = 6;
        public const int LAYER_BLOCKS = 7;
        public const int LAYER_IGNORE_RAYCAST = 2;
        
        #endregion
    }
}
