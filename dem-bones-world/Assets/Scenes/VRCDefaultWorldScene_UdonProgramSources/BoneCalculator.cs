using System;
using System.Text;
using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;

public class BoneCalculator : UdonSharpBehaviour
{
    [SerializeField] private TMP_Text p1SignText;
    [SerializeField] private TMP_Text p2SignText;
    void Start()
    {
        p1SignText.text = "waiting for player 1";
        p2SignText.text = "waiting for player 2+";
    }

    void Update()
    {
        VRCPlayerApi[] players = VRCPlayerApi.GetPlayers();
        for (int i = 0; i < players.Length; i++)
        {
            var text = new StringBuilder();
            
            VRCPlayerApi player = players[i];
            //player.SetAvatarEyeHeightByMeters((float) 1.69);

            Vector3 neck = player.GetBonePosition(HumanBodyBones.Neck);
            Vector3 upperChest = player.GetBonePosition(HumanBodyBones.UpperChest);
            Vector3 chest = player.GetBonePosition(HumanBodyBones.Chest);
            Vector3 spine = player.GetBonePosition(HumanBodyBones.Spine);
            Vector3 hip = player.GetBonePosition(HumanBodyBones.Hips);
            Vector3 upperLeg = player.GetBonePosition(HumanBodyBones.LeftUpperLeg);
            Vector3 lowerLeg = player.GetBonePosition(HumanBodyBones.LeftLowerLeg);
            Vector3 foot = player.GetBonePosition(HumanBodyBones.LeftFoot);
            Vector3 toes = player.GetBonePosition(HumanBodyBones.LeftToes);

            Vector3 zeroed = new Vector3(0, 0, 0);

            float neckLen = neck.Equals(zeroed) ? 0 : Vector3.Distance(neck, upperChest);
            if (!neck.Equals(zeroed) && upperChest.Equals(zeroed)) neckLen = Vector3.Distance(neck, chest);
            float upperChestLen = upperChest.Equals(zeroed) ? 0 : Vector3.Distance(upperChest, chest);
            float chestLen = chest.Equals(zeroed) ? 0 : Vector3.Distance(chest, spine);
            float spineLen = spine.Equals(zeroed) ? 0 : Vector3.Distance(spine, hip);
            float hipLen = hip.Equals(zeroed) ? 0 : Vector3.Distance(hip, upperLeg);
            float upperLegLen = upperLeg.Equals(zeroed) ? 0 : Vector3.Distance(upperLeg, lowerLeg);
            float lowerLegLen = lowerLeg.Equals(zeroed) ? 0 : Vector3.Distance(lowerLeg, foot);
            float footLen = foot.Equals(zeroed) ? 0 : Vector3.Distance(foot, toes);

            float torsoLen = neckLen + upperChestLen + chestLen + spineLen + hipLen;
            //float torsoLen = chestLen + spineLen;
            float legLen = upperLegLen + lowerLegLen;

            // Do something with the player...
            //if (i > 0) text.Append("\n\n");
            text.Append(@$"{players[i].displayName}
Avatar Height: {player.GetAvatarEyeHeightAsMeters()}
- Torso: {torsoLen}
- Legs: {legLen}

Raw:
- neck: {neckLen}
- upperChest: {upperChestLen}
- chest: {chestLen}
- spine: {spineLen}
- hip: {hipLen}
- upperLeg: {upperLegLen}
- lowerLeg: {lowerLegLen}
- foot: {footLen}");

            if (i == 0) p1SignText.text = text.ToString();
            else p2SignText.text = text.ToString();
        }

    }
}