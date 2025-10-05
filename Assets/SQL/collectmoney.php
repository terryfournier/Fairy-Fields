<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

if($prep_request = $mysqli->prepare("SELECT collect FROM players WHERE player_id = ?"))
{
    $prep_request->bind_param("i", $_POST["pid"]);
    $prep_request->execute();
    $result = $prep_request->get_result();

    if($row = $result->fetch_assoc())
    {
        echo $row['collect'];

        $result->free();
        $prep_request->close();

        if($put_zero = $mysqli->prepare("UPDATE players SET collect = 0 WHERE player_id = ?"))
        {
            $put_zero->bind_param("i", $_POST['pid']);
            $put_zero->execute();
        }
    }
}
else
{
    echo "0";
}

?>