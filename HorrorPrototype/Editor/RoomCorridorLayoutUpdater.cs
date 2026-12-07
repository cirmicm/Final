using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
namespace HorrorPrototype.Editor
{
    public static class RoomCorridorLayoutUpdater
    {
        public const float FloorSize = 100f;
        public const float SafeLobbyZ = 90f;
        public static Transform Child(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++) if (parent.GetChild(i).name == name) return parent.GetChild(i);
            throw new System.InvalidOperationException("Missing expected object: " + name);
        }
        public static Transform Root()
        {
            string name = SceneManager.GetActiveScene().name;
            if (name != "Level2" && name != "Level3") throw new System.InvalidOperationException("Updater only supports Level2 and Level3.");
            foreach (var go in SceneManager.GetActiveScene().GetRootGameObjects()) if (go.name == "HorrorPrototype") return go.transform;
            throw new System.InvalidOperationException("HorrorPrototype root missing.");
        }
        private static Transform Wall(Transform environment, string name, Vector3 position, Vector3 size, Material material)
        {
            Transform wall = null;
            for (int i = 0; i < environment.childCount; i++) if (environment.GetChild(i).name == name) wall = environment.GetChild(i);
            if (wall == null)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = name; wall = go.transform;
                wall.SetParent(environment, false); go.GetComponent<Renderer>().sharedMaterial = material;
                Undo.RegisterCreatedObjectUndo(go, "Add room wall");
            }
            Undo.RecordObject(wall, "Resize room wall"); wall.position = position; wall.localScale = size;
            return wall;
        }
        private static void Room(Transform env, string prefix, float xOuter, float xInner, float zMin, float zMax, float doorZ, Material material, string reusedRear = null)
        {
            float width = Mathf.Abs(xInner - xOuter), xMid = (xOuter + xInner) * 0.5f;
            const float height = 3.6f, thickness = 0.3f, doorway = 4f;
            Wall(env, prefix + "_Front", new Vector3(xMid, height / 2f, zMin), new Vector3(width, height, thickness), material);
            Wall(env, reusedRear ?? prefix + "_Rear", new Vector3(xMid, height / 2f, zMax), new Vector3(width, height, thickness), material);
            Wall(env, prefix + "_Outer", new Vector3(xOuter, height / 2f, (zMin + zMax) / 2f), new Vector3(thickness, height, zMax - zMin), material);
            float lowerEnd = doorZ - doorway / 2f, upperStart = doorZ + doorway / 2f;
            Wall(env, prefix + "_DoorLower", new Vector3(xInner, height / 2f, (zMin + lowerEnd) / 2f), new Vector3(thickness, height, lowerEnd - zMin), material);
            Wall(env, prefix + "_DoorUpper", new Vector3(xInner, height / 2f, (upperStart + zMax) / 2f), new Vector3(thickness, height, zMax - upperStart), material);
        }
        public static void ApplyRooms()
        {
            Transform root = Root(), env = Child(root, "Environment"); bool level3 = SceneManager.GetActiveScene().name == "Level3";
            var material = Child(env, "LeftWall").GetComponent<Renderer>().sharedMaterial;
            var floor = Child(env, "Floor"); Undo.RecordObject(floor, "Resize floor");
            floor.position = new Vector3(0f, floor.position.y, 50f); floor.localScale = new Vector3(FloorSize, floor.localScale.y, FloorSize);
            Wall(env, "LeftWall", new Vector3(-50f,1.8f,50f), new Vector3(0.3f,3.6f,100f), material);
            Wall(env, "RightWall", new Vector3(50f,1.8f,50f), new Vector3(0.3f,3.6f,100f), material);
            Wall(env, "BackWall", new Vector3(0f,1.8f,0f), new Vector3(100f,3.6f,0.3f), material);
            Wall(env, "EndWall", new Vector3(0f,1.8f,100f), new Vector3(100f,3.6f,0.3f), material);
            Room(env,"RoomA",-43f,-3f,12f,40f,level3?30f:26f,material,"DividerLeft");
            Room(env,"RoomB",43f,3f,12f,40f,level3?22f:26f,material,"DividerRight");
            Room(env,"RoomC",-43f,-3f,54f,82f,level3?62f:68f,material);
            Room(env,"RoomD",43f,3f,54f,82f,level3?74f:68f,material);
            var player = root.GetComponentInChildren<PrototypePlayer>(true); Undo.RecordObject(player.transform,"Move spawn"); player.transform.position = new Vector3(0f,0.03f,5f);
            var positions = level3 ? new[]{new Vector3(28f,1f,30f),new Vector3(-28f,1f,22f),new Vector3(-28f,1f,72f),new Vector3(28f,1f,62f)} : new[]{new Vector3(-28f,1f,26f),new Vector3(28f,1f,26f),new Vector3(28f,1f,68f),new Vector3(-28f,1f,68f)};
            int found = 0;
            foreach (var item in root.GetComponentsInChildren<PrototypeObject>(true))
            {
                if (item.Role != ObjectRole.Collectible) continue;
                string id = item.ItemId; int index;
                if (string.IsNullOrEmpty(id) || !int.TryParse(id.Substring(id.Length - 1),out index) || index < 0 || index > 3) throw new System.InvalidOperationException("Unexpected item ID: " + id);
                Undo.RecordObject(item.transform,"Move objective item"); item.transform.position = positions[index]; found++;
            }
            if (found != 4) throw new System.InvalidOperationException("Expected four existing objective items.");
            var cover = Child(env,"Cover"); Undo.RecordObject(cover,"Move cover"); cover.position = new Vector3(-20f,cover.position.y,46f);
        }
        public static void ApplySupport()
        {
            Transform root = Root(), env = Child(root,"Environment"), objects = Child(root,"Interactables");
            var material = Child(env,"LeftWall").GetComponent<Renderer>().sharedMaterial;
            Wall(env,"LobbyLeft",new Vector3(-25.8f,1.8f,92f),new Vector3(48.4f,3.6f,0.3f),material);
            Wall(env,"LobbyRight",new Vector3(25.8f,1.8f,92f),new Vector3(48.4f,3.6f,0.3f),material);
            Move(Child(objects,"ElevatorCabin"),new Vector3(0f,0f,94.1f));
            Move(Child(objects,"LeftDoor"),new Vector3(-0.8f,1.6f,92f)); Move(Child(objects,"RightDoor"),new Vector3(0.8f,1.6f,92f));
            Move(Child(objects,"ElevatorTravelButton"),new Vector3(0f,1.3f,95.6f));
            foreach (var sign in objects.GetComponentsInChildren<TMPro.TextMeshPro>(true))
            {
                if (sign.text.StartsWith("ELEVATOR")) Move(sign.transform,new Vector3(0f,3.1f,91.7f));
                else if (sign.text == "PASSWORD PANEL") Move(sign.transform,new Vector3(-5f,2.3f,90.55f));
            }
            foreach (var item in objects.GetComponentsInChildren<PrototypeObject>(true)) if (item.Role == ObjectRole.Keypad) Move(item.transform,new Vector3(-5f,1.3f,90.8f));
            var safe = Child(env,"SafeLobby_NoEnemyNav"); Move(safe,new Vector3(0f,1.5f,95f));
            var modifier = safe.GetComponent<Unity.AI.Navigation.NavMeshModifierVolume>(); Undo.RecordObject(modifier,"Resize safe lobby"); modifier.center = Vector3.zero; modifier.size = new Vector3(102f,5f,10f); modifier.area = 1;
            var monster = root.GetComponentInChildren<PrototypeMonster>(true); Move(monster.transform,new Vector3(0f,0.05f,47f));
            Undo.RecordObject(monster,"Relocate monster safe zone"); var so = new SerializedObject(monster); so.FindProperty("_safeLobbyZ").floatValue = SafeLobbyZ; so.ApplyModifiedProperties();
            var patrol = Child(root,"PatrolPoints"); Vector3[] points = {new Vector3(0f,0f,26f),new Vector3(-20f,0f,26f),new Vector3(0f,0f,68f),new Vector3(20f,0f,68f)};
            for(int i=0;i<points.Length;i++) Move(Child(patrol,"Patrol"+i),points[i]);
        }
        private static void Move(Transform target, Vector3 position) { Undo.RecordObject(target,"Reposition layout object"); target.position = position; }
    }
}
