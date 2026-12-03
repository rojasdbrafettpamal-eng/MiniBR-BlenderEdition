using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    public static Game I;
    public enum S { Menu, Play, Over }
    public S st = S.Menu;
    [System.NonSerialized] public List<Fighter> all = new List<Fighter>();
    [System.NonSerialized] public float zoneR = 90, hit;
    List<GameObject> loot = new List<GameObject>();
    Fighter me; Camera cam; Material baseMat; LineRenderer ring; GameObject prev, fighterPrefab, treePrefab; GUIStyle ls;
    Dictionary<Color, Material> mats = new Dictionary<Color, Material>();
    float yaw, pitch = 10, t0; int skin, joyId = -1; Vector2 joyO; string msg = "";
    static readonly string[] SN = { "Rojo", "Azul", "Verde", "Ninja", "Oro", "Rosa" };
    static readonly Color[] SH = { Color.red, new Color(.2f, .4f, 1f), Color.green, new Color(.1f, .1f, .1f), new Color(1f, .8f, .2f), Color.magenta };
    static readonly Color[] PA = { new Color(.2f, .2f, .3f), new Color(.9f, .9f, .9f), new Color(.3f, .2f, .1f), new Color(.1f, .1f, .1f), new Color(.4f, .1f, .5f), new Color(.2f, .2f, .6f) };
    static readonly int[] AC = { 0, 1, 2, 1, 2, 0 };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() { if (FindObjectOfType<Game>() == null) new GameObject("Game").AddComponent<Game>(); }

    void Awake()
    {
        I = this;
        var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseMat = p.GetComponent<Renderer>().sharedMaterial; Destroy(p);
        cam = Camera.main;
        if (!cam) { var g = new GameObject("Cam"); cam = g.AddComponent<Camera>(); g.tag = "MainCamera"; }
        if (!FindObjectOfType<Light>()) { var l = new GameObject("Sun").AddComponent<Light>(); l.type = LightType.Directional; l.transform.rotation = Quaternion.Euler(50, -30, 0); }
        fighterPrefab = Resources.Load<GameObject>("Fighters/BR_Fighter");
        treePrefab = Resources.Load<GameObject>("Environment/BR_Tree");
        Application.targetFrameRate = 60;
    }

    void Start() { BuildWorld(); Preview(); }

    public Material Mat(Color c)
    {
        Material m;
        if (!mats.TryGetValue(c, out m)) { m = new Material(baseMat); m.color = c; mats[c] = m; }
        return m;
    }

    GameObject P(PrimitiveType t, Vector3 pos, Vector3 sc, Color c, Transform par = null, bool col = true)
    {
        var g = GameObject.CreatePrimitive(t);
        if (!col) Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(par, false);
        g.transform.localPosition = pos; g.transform.localScale = sc;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        return g;
    }

    void BuildWorld()
    {
        Random.InitState(7);
        P(PrimitiveType.Cube, new Vector3(0, -.5f, 0), new Vector3(220, 1, 220), new Color(.3f, .55f, .25f));
        foreach (var s in new[] { -1, 1 })
        {
            P(PrimitiveType.Cube, new Vector3(s * 100, 5, 0), new Vector3(2, 10, 200), Color.gray);
            P(PrimitiveType.Cube, new Vector3(0, 5, s * 100), new Vector3(200, 10, 2), Color.gray);
        }
        for (int i = 0; i < 40; i++)
        {
            var sc = new Vector3(Random.Range(4f, 10f), Random.Range(3f, 6f), Random.Range(4f, 10f));
            P(PrimitiveType.Cube, new Vector3(Random.Range(-85f, 85f), sc.y / 2, Random.Range(-85f, 85f)), sc, Color.Lerp(new Color(.6f, .5f, .4f), Color.gray, Random.value));
        }
        for (int i = 0; i < 70; i++)
        {
            var p = new Vector3(Random.Range(-90f, 90f), 0, Random.Range(-90f, 90f));
            if (treePrefab)
            {
                var tree = Instantiate(treePrefab, p, Quaternion.identity);
                tree.name = "BlenderTree";
                var trunk = tree.AddComponent<CapsuleCollider>();
                trunk.radius = .32f; trunk.height = 3f; trunk.center = Vector3.up * 1.5f;
            }
            else
            {
                P(PrimitiveType.Cylinder, p + Vector3.up * 1.5f, new Vector3(.6f, 1.5f, .6f), new Color(.4f, .25f, .1f));
                P(PrimitiveType.Sphere, p + Vector3.up * 3.6f, Vector3.one * 3, new Color(.1f, .4f, .1f), null, false);
            }
        }
        Random.InitState(System.Environment.TickCount);
    }

    void Build(Transform t, int k)
    {
        if (fighterPrefab)
        {
            var model = Instantiate(fighterPrefab, t, false);
            model.name = "BlenderSurvivor_" + SN[k];
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            foreach (var r in model.GetComponentsInChildren<Renderer>())
            {
                var ms = r.materials;
                for (int i = 0; i < ms.Length; i++)
                {
                    var n = ms[i].name.ToLowerInvariant();
                    if (n.Contains("armor")) ms[i].color = SH[k];
                    else if (n.Contains("pants")) ms[i].color = PA[k];
                    else if (n.Contains("trim")) ms[i].color = Color.Lerp(SH[k], Color.black, .45f);
                }
                r.materials = ms;
            }
            return;
        }
        // Keep the original primitive look as a safe fallback if the imported models are absent.
        var sk = new Color(.9f, .7f, .55f); var sh = SH[k]; var pa = PA[k];
        P(PrimitiveType.Capsule, new Vector3(0, 1.15f, 0), new Vector3(.6f, .4f, .4f), sh, t, false);
        P(PrimitiveType.Sphere, new Vector3(0, 1.75f, 0), Vector3.one * .4f, sk, t, false);
        foreach (var x in new[] { -.14f, .14f }) P(PrimitiveType.Cube, new Vector3(x, .375f, 0), new Vector3(.22f, .75f, .25f), pa, t, false);
        foreach (var x in new[] { -.38f, .38f }) P(PrimitiveType.Cube, new Vector3(x, 1.15f, 0), new Vector3(.15f, .6f, .15f), sh, t, false);
        P(PrimitiveType.Cube, new Vector3(.3f, 1.2f, .4f), new Vector3(.1f, .1f, .6f), new Color(.15f, .15f, .15f), t, false);
        var ac = Color.Lerp(sh, Color.black, .5f);
        if (AC[k] == 1) P(PrimitiveType.Sphere, new Vector3(0, 1.9f, 0), new Vector3(.45f, .3f, .45f), ac, t, false);
        if (AC[k] == 2) P(PrimitiveType.Cube, new Vector3(0, 1.2f, -.28f), new Vector3(.4f, .5f, .2f), ac, t, false);
    }

    void Preview()
    {
        if (prev) Destroy(prev);
        prev = new GameObject("prev"); prev.transform.position = new Vector3(0, 200, 0);
        Build(prev.transform, skin);
    }

    Fighter Spawn(bool pl, int k)
    {
        var g = new GameObject(pl ? "Player" : "Bot");
        g.transform.position = new Vector3(Random.Range(-80f, 80f), 40, Random.Range(-80f, 80f));
        var cc = g.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = .4f; cc.center = new Vector3(0, .9f, 0);
        var f = g.AddComponent<Fighter>(); f.cc = cc; f.isPlayer = pl;
        Build(g.transform, k);
        all.Add(f);
        return f;
    }

    void Clear()
    {
        foreach (var f in all) if (f) Destroy(f.gameObject);
        all.Clear();
        foreach (var l in loot) if (l) Destroy(l);
        loot.Clear();
        if (ring) Destroy(ring.gameObject);
    }

    void StartMatch()
    {
        Clear(); if (prev) Destroy(prev);
        me = Spawn(true, skin);
        for (int i = 0; i < 15; i++) Spawn(false, Random.Range(0, 6));
        for (int i = 0; i < 40; i++)
        {
            bool med = i % 2 == 0;
            var g = P(PrimitiveType.Cube, new Vector3(Random.Range(-90f, 90f), .6f, Random.Range(-90f, 90f)), Vector3.one * .6f, med ? Color.white : Color.yellow, null, false);
            g.name = med ? "med" : "ammo"; loot.Add(g);
        }
        t0 = Time.time; zoneR = 90; yaw = 0; st = S.Play;
    }

    public void CheckEnd()
    {
        if (!me.alive) { msg = "ELIMINADO"; st = S.Over; return; }
        if (Alive() <= 1) { msg = "VICTORIA!"; st = S.Over; }
    }

    int Alive() { int n = 0; foreach (var f in all) if (f && f.alive) n++; return n; }

    Rect B(int i)
    {
        float h = Screen.height, W = Screen.width, s = h * .2f;
        if (i == 0) return new Rect(W - 1.3f * s, h - 1.4f * s, s, s);
        if (i == 1) return new Rect(W - 2.5f * s, h - 1.1f * s, s, s);
        return new Rect(W - 1.3f * s, h - 2.6f * s, s, s);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (st == S.Menu)
        {
            if (prev) prev.transform.Rotate(0, 40 * dt, 0);
            cam.transform.position = new Vector3(0, 201.2f, 3.5f); cam.transform.rotation = Quaternion.Euler(0, 180, 0);
            return;
        }
        if (st != S.Play) return;
        zoneR = Mathf.Lerp(90, 8, (Time.time - t0) / 180f);
        Ring(); hit -= dt;

        Vector2 mv = Vector2.zero, look = Vector2.zero; bool fire = false, jump = false, rel = false;
#if UNITY_EDITOR || UNITY_STANDALONE
        mv = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        look = new Vector2(Input.GetAxis("Mouse X"), -Input.GetAxis("Mouse Y")) * 3;
        fire = Input.GetMouseButton(0); jump = Input.GetKey(KeyCode.Space); rel = Input.GetKeyDown(KeyCode.R);
#endif
        foreach (Touch t in Input.touches)
        {
            var p = new Vector2(t.position.x, Screen.height - t.position.y);
            bool end = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            bool began = t.phase == TouchPhase.Began;
            if (t.fingerId == joyId)
            {
                if (end) joyId = -1;
                else { mv = Vector2.ClampMagnitude((p - joyO) / (Screen.height * .12f), 1); mv.y = -mv.y; }
                continue;
            }
            if (end) continue;
            if (began && joyId < 0 && p.x < Screen.width * .4f) { joyId = t.fingerId; joyO = p; continue; }
            if (B(0).Contains(p)) fire = true;
            else if (B(1).Contains(p)) { if (began) jump = true; }
            else if (B(2).Contains(p)) { if (began) rel = true; }
            else look += new Vector2(t.deltaPosition.x, -t.deltaPosition.y) * .15f;
        }

        yaw += look.x; pitch = Mathf.Clamp(pitch + look.y, -25, 60);
        me.transform.rotation = Quaternion.Euler(0, yaw, 0);
        me.Step(me.transform.rotation * new Vector3(mv.x, 0, mv.y), jump);
        if (rel) me.Reload();
        var q = Quaternion.Euler(pitch, yaw, 0);
        var pivot = me.transform.position + Vector3.up * 1.6f + q * Vector3.right * .5f;
        cam.transform.position = pivot - q * Vector3.forward * 3.5f; cam.transform.rotation = q;
        if (fire) me.Fire(cam.transform.position + cam.transform.forward * 3.8f, cam.transform.forward, 1f);

        for (int i = loot.Count - 1; i >= 0; i--)
        {
            var l = loot[i];
            if (!l) { loot.RemoveAt(i); continue; }
            l.transform.Rotate(0, 90 * dt, 0);
            foreach (var f in all)
                if (f && f.alive && (f.transform.position - l.transform.position).sqrMagnitude < 2.5f)
                {
                    if (l.name == "med") f.hp = Mathf.Min(100, f.hp + 40); else f.reserve += 30;
                    Destroy(l); loot.RemoveAt(i); break;
                }
        }
    }

    void Ring()
    {
        if (!ring)
        {
            ring = new GameObject("ring").AddComponent<LineRenderer>();
            ring.loop = true; ring.positionCount = 64; ring.startWidth = ring.endWidth = .6f; ring.sharedMaterial = Mat(Color.red);
        }
        for (int i = 0; i < 64; i++)
        {
            float a = i * Mathf.PI * 2 / 64;
            ring.SetPosition(i, new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * zoneR + Vector3.up * .3f);
        }
    }

    void OnGUI()
    {
        float h = Screen.height, W = Screen.width;
        if (ls == null) { ls = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold }; ls.normal.textColor = Color.white; }
        ls.fontSize = (int)(h * .045f); GUI.skin.button.fontSize = (int)(h * .05f); GUI.skin.box.fontSize = (int)(h * .035f);
        if (st != S.Play)
        {
            GUI.Label(new Rect(0, h * .05f, W, h * .12f), st == S.Over ? msg : "MINI BATTLE ROYALE", ls);
            if (st == S.Over)
            {
                GUI.Label(new Rect(0, h * .2f, W, h * .1f), "Kills: " + me.kills, ls);
                if (GUI.Button(new Rect(W / 2 - h * .3f, h * .45f, h * .6f, h * .14f), "VOLVER")) { Clear(); st = S.Menu; Preview(); }
                return;
            }
            GUI.Label(new Rect(0, h * .72f, W, h * .1f), "Skin: " + SN[skin], ls);
            if (GUI.Button(new Rect(W / 2 - h * .5f, h * .72f, h * .15f, h * .1f), "<")) { skin = (skin + 5) % 6; Preview(); }
            if (GUI.Button(new Rect(W / 2 + h * .35f, h * .72f, h * .15f, h * .1f), ">")) { skin = (skin + 1) % 6; Preview(); }
            if (GUI.Button(new Rect(W / 2 - h * .3f, h * .84f, h * .6f, h * .13f), "JUGAR")) StartMatch();
            return;
        }
        GUI.color = Color.black; GUI.DrawTexture(new Rect(20, 20, h * .5f, h * .04f), Texture2D.whiteTexture);
        GUI.color = Color.green; GUI.DrawTexture(new Rect(20, 20, h * .5f * Mathf.Max(0, me.hp) / 100f, h * .04f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(0, 10, W, h * .08f), "Vivos: " + Alive() + "   Kills: " + me.kills, ls);
        GUI.Label(new Rect(0, h * .9f, W * .6f, h * .08f), me.ammo + " / " + me.reserve + (me.relT > 0 ? "  recargando" : ""), ls);
        GUI.Label(new Rect(W / 2 - 50, h / 2 - 50, 100, 100), hit > 0 ? "X" : "+", ls);
        if (new Vector2(me.transform.position.x, me.transform.position.z).magnitude > zoneR)
            GUI.Label(new Rect(0, h * .12f, W, h * .08f), "FUERA DE LA ZONA!", ls);
        GUI.Box(B(0), "FUEGO"); GUI.Box(B(1), "SALTAR"); GUI.Box(B(2), "RECARGAR");
        if (joyId >= 0) GUI.Box(new Rect(joyO.x - h * .1f, joyO.y - h * .1f, h * .2f, h * .2f), "");
    }
}

public class Fighter : MonoBehaviour
{
    public bool isPlayer, alive = true;
    public float hp = 100, relT;
    public int ammo = 30, reserve = 90, kills;
    public CharacterController cc;
    float vy, fireT, wanderT; Vector3 wander;

    public void Step(Vector3 mv, bool jump)
    {
        if (cc.isGrounded) vy = jump ? 6 : -1;
        vy -= 20 * Time.deltaTime;
        cc.Move((mv * 5.5f + Vector3.up * vy) * Time.deltaTime);
    }

    public void Reload() { if (relT <= 0 && ammo < 30 && reserve > 0) relT = 1.5f; }

    public void Fire(Vector3 o, Vector3 d, float spread)
    {
        if (fireT > 0 || relT > 0) return;
        if (ammo <= 0) { Reload(); return; }
        fireT = isPlayer ? .12f : .45f; ammo--;
        d = Quaternion.Euler(Random.Range(-spread, spread), Random.Range(-spread, spread), 0) * d;
        RaycastHit h;
        if (Physics.Raycast(o, d, out h, 80))
        {
            var f = h.collider.GetComponentInParent<Fighter>();
            if (f && f != this && f.alive) { f.Hurt(isPlayer ? 18 : 9, this); if (isPlayer) Game.I.hit = .2f; }
        }
    }

    public void Hurt(float dmg, Fighter by) { hp -= dmg; if (hp <= 0) Die(by); }

    void Die(Fighter by)
    {
        if (!alive) return;
        alive = false; if (by) by.kills++;
        if (cc) Destroy(cc);
        transform.Rotate(90, 0, 0);
        Game.I.CheckEnd();
    }

    void Update()
    {
        if (!alive || Game.I.st != Game.S.Play) return;
        fireT -= Time.deltaTime;
        if (relT > 0) { relT -= Time.deltaTime; if (relT <= 0) { int n = Mathf.Min(30 - ammo, reserve); ammo += n; reserve -= n; } }
        var p = transform.position; var c = new Vector3(p.x, 0, p.z);
        if (c.magnitude > Game.I.zoneR) { hp -= 4 * Time.deltaTime; if (hp <= 0) Die(null); }
        if (!isPlayer && alive) Bot(p, c);
    }

    void Bot(Vector3 p, Vector3 c)
    {
        Fighter tg = null; float best = 30;
        foreach (var f in Game.I.all)
            if (f && f != this && f.alive) { float d = Vector3.Distance(f.transform.position, p); if (d < best) { best = d; tg = f; } }
        Vector3 mv = Vector3.zero;
        if (c.magnitude > Game.I.zoneR * .85f) { mv = -c.normalized; transform.rotation = Quaternion.LookRotation(mv); }
        else if (tg != null)
        {
            var d = tg.transform.position - p; d.y = 0;
            if (d.sqrMagnitude > .01f) transform.rotation = Quaternion.LookRotation(d);
            mv = best > 12 ? d.normalized : Vector3.zero;
            var o = p + Vector3.up * 1.4f; var dir = (tg.transform.position + Vector3.up * 1.2f - o).normalized;
            Fire(o + dir * .7f, dir, 3f + best * .15f);
        }
        else
        {
            wanderT -= Time.deltaTime;
            if (wanderT <= 0) { wanderT = 3; wander = Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward; }
            mv = wander; transform.rotation = Quaternion.LookRotation(wander);
        }
        if (ammo == 0) Reload();
        Step(mv, false);
    }
}
