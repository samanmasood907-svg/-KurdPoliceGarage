using System;
using System.Drawing;
using GTA;
using GTA.Audio;
using GTA.Math;
using LemonUI;
using LemonUI.Menus;

public class KurdPoliceGarage : Script
{
    private ObjectPool pool;
    private NativeMenu menu;
    private Vector3 garagePos = new Vector3(454.6f, -1017.4f, 28.4f);

    public KurdPoliceGarage()
    {
        pool = new ObjectPool();
        menu = new NativeMenu("GARAJI SAYARAY POLICE", "[Up/Down] Jula | [A] Dagrtin | [X] Daxstn");
        pool.Add(menu);

        AddPoliceCar("1. Baller Armored (Barewbar)", "baller6");
        AddPoliceCar("2. FIB Buffalo (Jegri Police)", "fbi");
        AddPoliceCar("3. Dorado Cruiser (Afsari Police)", "poldorado");
        AddPoliceCar("4. FIB Granger (Swat)", "fbi2");
        AddPoliceCar("5. Police Interceptor", "police3");
        AddPoliceCar("6. Sheriff SUV", "sheriff2");

        menu.SelectedIndexChanged += (sender, e) =>
        {
            Audio.PlaySoundFrontend("NAV_UP_DOWN", "HUD_FRONTEND_DEFAULT_SOUNDSET");
        };

        menu.Closed += (sender, e) =>
        {
            Audio.PlaySoundFrontend("BACK", "HUD_FRONTEND_DEFAULT_SOUNDSET");
        };

        Tick += OnTick;
    }

    private void AddPoliceCar(string title, string modelName)
    {
        NativeItem item = new NativeItem(title);
        item.Activated += (sender, e) =>
        {
            Audio.PlaySoundFrontend("SELECT", "HUD_FRONTEND_DEFAULT_SOUNDSET");
            SpawnPoliceVehicle(modelName);
        };
        menu.Add(item);
    }

    private void SpawnPoliceVehicle(string modelName)
    {
        Ped player = Game.Player.Character;
        Model model = new Model(modelName);
        model.Request(1500);

        if (model.IsInCdImage && model.IsValid)
        {
            if (player.IsInVehicle())
            {
                player.CurrentVehicle.Delete();
            }

            Vehicle veh = World.CreateVehicle(model, player.Position + player.ForwardVector * 3.0f, player.Heading);
            if (veh != null)
            {
                veh.IsPersistent = true;
                player.SetIntoVehicle(veh, VehicleSeat.Driver);
                GTA.UI.Notification.Show("~g~Sayaray Police bo Online amadaya!");
            }
            else
            {
                GTA.UI.Notification.Show("~r~Kisha haya la Spawn!");
            }
        }
        else
        {
            GTA.UI.Notification.Show("~r~Model load nabu!");
        }

        model.MarkAsNoLongerNeeded();
        menu.Visible = false;
    }

    private void OnTick(object sender, EventArgs e)
    {
        pool.Process();

        Ped player = Game.Player.Character;
        float distance = player.Position.DistanceTo(garagePos);

        if (distance < 35.0f)
        {
            World.DrawMarker(MarkerType.VerticalCylinder, garagePos - new Vector3(0, 0, 1.0f), Vector3.Zero, Vector3.Zero, new Vector3(2.5f, 2.5f, 1.0f), Color.Blue);
        }

        if (distance < 2.0f && !menu.Visible)
        {
            menu.Visible = true;
        }
    }
}
