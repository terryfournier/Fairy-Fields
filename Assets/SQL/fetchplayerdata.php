<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

if($prep_request = $mysqli->prepare("SELECT player_id, player_name, player_dragonscale, player_pppowder, player_level, player_currentexp FROM players WHERE player_id = ?"))
{
    $prep_request->bind_param("i", $_POST["pid"]);
    $prep_request->execute();
    $prep_request->bind_result($result['id'], $result['username'], $result['dragonscale'], $result['perlinpinpin'], $result['level'], $result['currentexp']);
    $prep_request->fetch();

    echo json_encode($result, JSON_UNESCAPED_SLASHES);
}
else
{
    echo "Erreur !";
}

?>