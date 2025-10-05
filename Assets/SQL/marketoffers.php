<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

$mysqli->real_query("SELECT offer_id, item_id, price, quantity FROM (market INNER JOIN players ON market.seller_id = players.player_id)");
$result = $mysqli->use_result();

$jsonToSend = array();

foreach($result as $value)
{
    $json = array(
        'offerID' => $value["offer_id"],
        'itemID' => $value["item_id"],
        'price' => $value["price"],
        'quantity' => $value["quantity"],
    );
    
    array_push($jsonToSend, $json);
}

$finalSend = json_encode($jsonToSend, JSON_UNESCAPED_SLASHES);

echo $finalSend;

?>