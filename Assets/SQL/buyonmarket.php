<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

if($pidr = $mysqli->prepare("SELECT seller_id, price FROM market WHERE offer_id = ?"))
{
    $pidr->bind_param("i", $_POST['offerid']);
    $pidr->execute();
    $resultpidr = $pidr->get_result();

    if($rowpidr = $resultpidr->fetch_assoc())
    {
        $resultpidr->free();
        $pidr->close();

        echo $_POST['offerid'] . ">" . $rowpidr['seller_id'] . ">" . $rowpidr['price'];

        if($prep_request = $mysqli->prepare("SELECT collect FROM players WHERE player_id = ?"))
        {
            $prep_request->bind_param("i", $rowpidr["seller_id"]);
            $prep_request->execute();
            $result = $prep_request->get_result();
    
            if($row = $result->fetch_assoc())
            {
                $result->free();
                $prep_request->close();
    
                if($put_zero = $mysqli->prepare("UPDATE players SET collect = ? WHERE player_id = ?"))
                {
                    $newCollectValue = $row['collect'] + $rowpidr['price'];
                    echo $newCollectValue;
                    $put_zero->bind_param("ii", $newCollectValue, $rowpidr['seller_id']);
                    $put_zero->execute();
                }
    
                if($deleteOffer = $mysqli->prepare("DELETE FROM market WHERE offer_id = ?"))
                {
                    $deleteOffer->bind_param("i", $_POST['offerid']);
                    $deleteOffer->execute();
                }
            }
        }
    }
}


?>