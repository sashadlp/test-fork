using System;
using UnityEngine;
//Sasha Passas Youssi GP GR2
public class GameLoop : MonoBehaviour
{
    //Constantes et Variable du Héros
    const string HERO_GAMEOBJECT_NAME = "Hero";
    const string HERO_VISUAL_ALIVE_GAMEOBJECT_NAME = "AliveVisual";
    const string HERO_VISUAL_DEAD_GAMEOBJECT_NAME = "DeadVisual";
    const float HERO_HORIZONTAL_MOVE_SPEED = 4f;
    const float HERO_CLIMB_SPEED = 3f;
    const float HERO_JUMP_HORIZONTAL_MOVE_SPEED = 3f;
    const float HERO_JUMP_MAX_HEIGHT = 1.0f;
    const float HERO_JUMP_SPEED = 5f;
    const float HERO_FALL_SPEED = 2.5f;

    enum HeroState
    {
        OnFloor = 0,
        OnLadder,
        Jumping,
        Falling,
    }

    private HeroState heroState = HeroState.OnFloor;
    private Transform heroTransform;
    private float heroMoveDir = 0f;
    private float heroJumpDelta = 0f;
    private float heroJumpStartY = 0f;

    //Constantes et Variables des délimitations de l'arène du jeu
    const float ARENA_SIZE = 17f;

    //Constantes et variables liées aux échelles du jeu
    const string LADDERS_PARENT_GAMEOBJECT_NAME = "Ladders";
    const float LADDER_RECTANGLE_SIZE = 1f;

    private Transform laddersParentTransform;

    //Constantes et variables liées au sol du jeu
    const string GROUND_PARENT_GAMEOBJECT_NAME = "Grounds";
    const float GROUND_RECTANGLE_SIZE = 1f;

    private Transform groundsParentTransform;

    //Constantes et variables liées à la zone de victoire
    const string VICTORY_POINT_GAMEOBJECT_NAME = "VictoryPoint";
    const float VICTORY_AREA_SIZE = 1f;
    private Transform victoryPointTransform;

    //Constantes et variables liées aux barils
    const string BARRELS_PARENT_GAMEOBJECT_NAME = "Barrels";
    const float BARREL_MOVE_SPEED = 2;
    const float BARREL_HITBOX_WIDTH = 0.5f;
    const float BARREL_HITBOX_HEIGHT = 0.5f;
    private Transform barrelsParentTransform;

    //Constantes et variables liées à l'ennemi
    const string ENEMY_GAMEOBJECT_NAME = "Enemy";
    const float ENEMY_HITBOX_SIZE = 1f;
    private Transform enemyTransform;

    //Constantes et variables liées à l'écran de victoire
    const string VICTORY_SCREEN_GAMEOBJECT_NAME = "VictoryScreen";
    private GameObject victoryScreenGameObject;

    //Constantes et variables liées à l'écran de défaite
    const string GAMEOVER_SCREEN_GAMEOBJECT_NAME = "GameOverScreen";
    private GameObject gameOverScreenGameObject;

    //Variables liées de l'état du jeu
    private bool isGameRunning = true;

    private void Start()
    {
        //TODO: 
        //- Retrouver le transform "Hero" en enfant du gameObject de ce composant et le stocker dans la variable heroTransform
        heroTransform = transform.Find(HERO_GAMEOBJECT_NAME);  
        //- Retrouver le transform "Grounds" en enfant du gameObject de ce composant et le stocker dans la variable groundsParentTransform
        groundsParentTransform = transform.Find(GROUND_PARENT_GAMEOBJECT_NAME);        
        //- Retrouver le transform "Ladders" en enfant du gameObject de ce composant et le stocker dans la variable laddersParentTransform
        laddersParentTransform = transform.Find(LADDERS_PARENT_GAMEOBJECT_NAME);        
        //- Retrouver le transform "Barrels" en enfant du gameObject de ce composant et le stocker dans la variable barrelsParentTransform
        barrelsParentTransform = transform.Find(BARRELS_PARENT_GAMEOBJECT_NAME);
        //- Retrouver le transform "Enemy" en enfant du gameObject de ce composant et le stocker dans la variable enemyTransform
        enemyTransform = transform.Find(ENEMY_GAMEOBJECT_NAME);
        //- Retrouver le transform "VictoryPoint" en enfant du gameObject de ce composant et le stocker dans la variable victoryPointTransform
        victoryPointTransform =transform.Find(VICTORY_POINT_GAMEOBJECT_NAME);
        //- Retrouver le transform "VictoryScreen" en enfant du gameObject de ce composant et le stocker dans la variable victoryScreenGameObject
        Transform victoryScreenTransform = transform.Find(VICTORY_SCREEN_GAMEOBJECT_NAME);
        if (victoryScreenTransform !=null) {
            victoryScreenGameObject =victoryScreenTransform.gameObject;
            victoryScreenGameObject.SetActive(false);

        }
        //- Retrouver le transform "GameOverScreen" en enfant du gameObject de ce composant et le stocker dans la variable gameOverScreenGameObject
        Transform gameOverScreenTransform = transform.Find(GAMEOVER_SCREEN_GAMEOBJECT_NAME);
        if (gameOverScreenTransform != null) {
            gameOverScreenGameObject=gameOverScreenTransform.gameObject ;
            gameOverScreenGameObject.SetActive(false);
        }
        
    }

    private 

    void Update()
    {
        if (isGameRunning) {
            ManageHero();
            ManageBarrels();
            ClampHeroPositionToArenaBounds();
            CheckVictoryCondition();
            CheckGameOverCondition();
        }
    }

    private void ManageBarrels()
    {
        //TODO: Parcourir les enfants de barrelsParentTransform
        
        //Les barils utilisent des rigidbody pour se déplacer de gauche à droite
        //Il faut inverser leur vitesse dès qu'ils atteignent les limites de l'arène
        //Vous pouvez utilisez récupérer leur Rigidbody et utiliser la variable linearVelocityX pour changer leur vitesse.
        //La vitesse des barils est déterminée par la constante BARREL_MOVE_SPEED
        float arenaLimit = ARENA_SIZE / 2f;
        foreach (Transform barrels in barrelsParentTransform)
        {
            Rigidbody2D rigidbarrels = barrels.GetComponent<Rigidbody2D>();
            if (rigidbarrels!=null)
            {
                if (Mathf.Approximately(rigidbarrels.linearVelocityX,0))
                {
                    rigidbarrels.linearVelocityX = BARREL_MOVE_SPEED;
                }

                if (barrels.position.x>= arenaLimit && rigidbarrels.linearVelocityX>0)
                {
                    rigidbarrels.linearVelocityX = -BARREL_MOVE_SPEED;
                }else if (barrels.position.x <= -arenaLimit && rigidbarrels.linearVelocityX < 0)
                {
                    rigidbarrels.linearVelocityX = BARREL_MOVE_SPEED;
                }
            }
            


        }
    }

    private void CheckVictoryCondition()
    {
        //TODO: La zone d'arrivée est disponible à l'aide du transform victoryPointTransform
        //Vous pouvez utiliser VICTORY_AREA_SIZE pour vérifier le héros est à proximité de la zone d'arrivée (c'est un carré).
        //Tips : Vous pouvez créer les fonctions suivantes pour vous aider
        
       
        bool IsPointInsideRectangle(Vector3 point, Vector3 center, float width, float height)
        {
            bool insideX = point.x >= center.x - (width/2f) && point.x <= center.x + (width/2f);
            bool insideY = point.y >= center.y - (height/2f) && point.y <= center.y + (height/2f);
            return insideX && insideY;
        }
        bool IsHeroTouchingVictoryArea()
        {
            if (heroTransform == null || victoryPointTransform == null) return false;
            return IsPointInsideRectangle(
                heroTransform.position, 
                victoryPointTransform.position,
                VICTORY_AREA_SIZE,
                VICTORY_AREA_SIZE);
        }

        void StopBarrels()
        {
            foreach (Transform barrel in barrelsParentTransform)
            {
                Rigidbody2D rigidBarrels = barrel.GetComponent<Rigidbody2D>();
                if (rigidBarrels != null)
                {
                    rigidBarrels.linearVelocity = Vector3.zero; 
                    rigidBarrels.simulated = false;           
                }
            }
        }

        if (IsHeroTouchingVictoryArea())
        {
            isGameRunning = false;
            StopBarrels();
            if (victoryScreenGameObject!=null)
            {
                victoryScreenGameObject.SetActive(true);
            }
        }
        //Pensez à afficher l'écran de victoire via victoryScreenGameObject
        //Et à modifier isGameRunning pour que le jeu arrête de tourner.
        
        
    }

    private void CheckGameOverCondition()
    {
        bool IsHeroTouchingBarrel()
        {
            foreach (Transform barrel in barrelsParentTransform)
            {
                if (IsPointInsideRectangle(heroTransform.position, barrel.position, BARREL_HITBOX_WIDTH, BARREL_HITBOX_HEIGHT))
                {
                    return true;
                }
            }
            return false;
        }
        bool IsPointInsideRectangle(Vector3 point, Vector3 center, float width, float height)
        {
            bool insideX = point.x >= center.x - (width/2f) && point.x <= center.x + (width/2f);
            bool insideY = point.y >= center.y - (height/2f) && point.y <= center.y + (height/2f);
            return insideX && insideY;
        }
        bool IsHeroTouchingEnemy()
        {
            if (heroTransform == null || enemyTransform == null) return false;

            return IsPointInsideRectangle(heroTransform.position, enemyTransform.position, ENEMY_HITBOX_SIZE, ENEMY_HITBOX_SIZE);
        }

        void StopBarrels()
        {
            foreach (Transform barrel in barrelsParentTransform)
            {
                Rigidbody2D rigidBarrels = barrel.GetComponent<Rigidbody2D>();
                if (rigidBarrels != null)
                {
                    rigidBarrels.linearVelocity = Vector2.zero;
                    rigidBarrels.simulated = false;
                }
            }
        }

        void HeroDie()
        {
            Transform aliveVisual = heroTransform.Find(HERO_VISUAL_ALIVE_GAMEOBJECT_NAME);
            Transform deadVisual = heroTransform.Find(HERO_VISUAL_DEAD_GAMEOBJECT_NAME);

            if (aliveVisual != null) aliveVisual.gameObject.SetActive(false);
            if (deadVisual != null) deadVisual.gameObject.SetActive(true);
        }

        
        if (IsHeroTouchingBarrel() || IsHeroTouchingEnemy())
        {
            isGameRunning = false;
            StopBarrels();
            HeroDie();

            if (gameOverScreenGameObject != null)
            {
                gameOverScreenGameObject.SetActive(true);
            }
        }
    } 

    private void ClampHeroPositionToArenaBounds()
    {
        //TODO: Vérifier que le héros reste bien dans l'arène de jeu en horizontal
        //La position de départ de l'arène est déterminée par la position du composant actuel
        //La taille de l'arène est déterminée par la constante ARENA_SIZE
        //A partir de ces 2 informations, il faut faire en sorte que le héros reste entre ces 2 bornes en X.
        if (heroTransform == null) return;
        float arenaCenterX = transform.position.x;
        float halfArena = ARENA_SIZE / 2f;

        float minX = arenaCenterX ; //j'ai pas fait arenaCenterX-(halfArena*) car sinon je pouvais pas depasser la moitier et je n'arrive pas a comprendre comment le modifier autrement
        float maxX = arenaCenterX + (halfArena*2);
        Vector3 currentPos = heroTransform.position;
        currentPos.x = Mathf.Clamp(currentPos.x, minX, maxX);
        heroTransform.position = currentPos;
    }

    private void ManageHero()
    {
        //TODO: Gérer les mouvements du héros en fonction de la variable heroState

        //TODO:
        //Si le héros est dans l'état "OnFloor": 
        //Gérer les déplacements horizontaux
        //Détecter si le héros est à proximité d'une échelle en effectuant un test AABB entre la position du héros et la position des échelles
        //la constante LADDER_RECTANGLE_SIZE vous donne la taille du rectangle AABB en longueur et hauteur (c'est un carré)
        //Si le héros appuie sur la touche du haut et qu'il est à proximité d'une échelle il bascule dans l'état "OnLadder"
        //si le héros appuie sur la touche de saut, il bascule dans l'état "Jumping"
        //Tips : Vous pouvez créer les fonctions suivantes pour vous aider
        if (heroState == HeroState.OnFloor)
        {
            if (Input.GetKey(KeyCode.LeftArrow))HeroMoveLeft();
            else if (Input.GetKey(KeyCode.RightArrow))HeroMoveRight();
            else  HeroMoveStop();
            heroTransform.position += new Vector3(heroMoveDir * HERO_HORIZONTAL_MOVE_SPEED * Time.deltaTime, 0, 0);
            if (Input.GetKey(KeyCode.UpArrow)&& IsHeroInsideLadder())
            {
                HeroClimbStart();
            }

            if (Input.GetKey(KeyCode.Space))
            {
                HeroJumpStart();
            }
           
        }
        else if (heroState==HeroState.OnLadder)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                heroTransform.position += new Vector3(0, HERO_CLIMB_SPEED * Time.deltaTime, 0);

            }

            if (IsHeroInsideFloor())
            {
                HeroClimbStop();
            }

            if (!IsHeroInsideLadder()&&!IsHeroInsideFloor())
            {
                heroState = HeroState.OnFloor;
            }
        }
        else if (heroState==HeroState.Jumping)
        {
            HeroJump();

            float jumpMove = 0f;
            if (Input.GetKey(KeyCode.LeftArrow)) jumpMove = -1f;
            else if (Input.GetKey(KeyCode.RightArrow))jumpMove = 1f;
            heroTransform.position += new Vector3(jumpMove * HERO_JUMP_HORIZONTAL_MOVE_SPEED * Time.deltaTime, 0, 0);
            if (HasHeroReachJumpMaxHeight())
            {
                HeroFallStart();
            }
        }
        else if (heroState==HeroState.Falling)
        {
           HeroFall();
           HeroFallStop();
        }
        void HeroMoveLeft()
        {
           heroMoveDir = -1f; 
        }

        void HeroMoveRight()
        {
            heroMoveDir = 1f;
        } 
        void HeroMoveStop()
        {
            heroMoveDir = 0f;
        }

        void HeroClimbStart()
        {
            heroState = HeroState.OnLadder;
        }


        void HeroClimbStop()
        {
            heroState = HeroState.OnFloor;
            heroMoveDir = 0f;
                
        }

        void HeroJumpStart(){
            heroState = HeroState.Jumping;
            heroJumpStartY = heroTransform.position.y;
            heroJumpDelta = 0f;
        }
        bool IsPointInsideRectangle(Vector3 point, Vector3 center, float width, float height)
        {
            bool insideX = point.x >= center.x - (width/2f) && point.x <= center.x + (width/2f);
            bool insideY = point.y >= center.y - (height/2f) && point.y <= center.y + (height/2f);
            return insideX && insideY;
        }
       
        bool IsHeroInsideFloor()
        {
            if(groundsParentTransform==null)return false;
            foreach (Transform ground in groundsParentTransform)
            {
                if (IsPointInsideRectangle(heroTransform.position, ground.position, GROUND_RECTANGLE_SIZE, GROUND_RECTANGLE_SIZE))
                {
                    return true;
                }
            }
            return false;
        }
        
        
        
        //TODO:
        //Si le héros est dans l'état "OnLadder"
        //Le héros peut grimper à l'échelle (vers le haut uniquement)
        //Si le héros ne touche plus ni du sol ni une échelle, il bascule dans l'état "OnFloor"
        //(Il sera juste au dessus du sol)
        //Tips : Vous pouvez créer les fonctions suivantes pour vous aider
        bool IsHeroInsideLadder()
        {
            if (laddersParentTransform == null) return false;

            foreach (Transform ladder in laddersParentTransform)
            {
                if (IsPointInsideRectangle(heroTransform.position, ladder.position,LADDER_RECTANGLE_SIZE, LADDER_RECTANGLE_SIZE))
                {
                    return true;
                }
            }

            return false;
        }
            
    
        
        //Utilisez la constante HERO_CLIMB_SPEED pour monter

        //TODO:
        //Si le héros est dans l'état "Jumping"
        //Le héros saute vers le haut en utilisant la constante HERO_JUMP_SPEED
        //Dès qu'il a atteint la hauteur maximum de saut HERO_JUMP_MAX_HEIGHT, le héros bascule dans l'état "Falling"
        //Tips : Vous pouvez créer les fonctions suivantes pour vous aider
       void HeroJump()
               {
                   float jumpStep = HERO_JUMP_SPEED * Time.deltaTime;
                   heroTransform.position += new Vector3(0, jumpStep, 0);
                   heroJumpDelta += jumpStep;
               }

       
        bool HasHeroReachJumpMaxHeight()
        {
            return heroJumpDelta >= HERO_JUMP_MAX_HEIGHT;
        }

        //TODO:
        //Si le héros est dans l'état "Falling"
        //Le héros saute vers le haut en utilisant la constante HERO_FALL_SPEED
        //Quand le héros a fini de parcourir sa distance de saut, il bascule dans l'état "OnFloor"
        //Tips : Vous pouvez créer les fonctions suivantes pour vous aider
        void HeroFallStart()
               {
                   heroState = HeroState.Falling;
               }
          void HeroFall()=>heroTransform.position += new Vector3(0, -HERO_FALL_SPEED * Time.deltaTime, 0);
                bool HeroFallStop()
                {
                    if (IsHeroFinishedFalling())
                    {
                        heroState = HeroState.OnFloor;
                        heroJumpDelta = 0f;
                        return true;
                    }
        
                    return false;
                }
        bool IsHeroFinishedFalling()
        {
            return IsHeroInsideFloor();
        }
    }
}