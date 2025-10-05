<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

if($prep_request = $mysqli->prepare("INSERT INTO players (player_name) VALUES (?)"))
{
    $prep_request->bind_param("s", $_POST['username']);
    $prep_request->execute();

    echo $prep_request->insert_id;
}
else
{
    echo 'E';
}

?>