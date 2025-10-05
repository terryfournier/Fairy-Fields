<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

if($prep_request = $mysqli->prepare("UPDATE players SET player_dragonscale = ?, player_pppowder = ?, player_level = ?, player_currentexp = ? WHERE player_id = ?"))
{
    $prep_request->bind_param("iiidi", $_POST['ds'], $_POST['ppp'], $_POST['level'], $_POST['exp'], $_POST['pid']);
    $prep_request->execute();

    echo 'Saving data';
}

?>