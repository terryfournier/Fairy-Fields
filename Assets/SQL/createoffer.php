<?php

$mysqli = new mysqli("localhost", "root", "", "unity"); //connect the Unity local database

if($prep_request = $mysqli->prepare("INSERT INTO market (seller_id, item_id, price, quantity) VALUES (?, ?, ?, ?)"))
{
    $prep_request->bind_param("isii", $_POST['sellerID'], $_POST['item_id'], $_POST['price'], $_POST['quantity']);
    $prep_request->execute();

    echo 'New row ' . $prep_request->affected_rows . '<br/>';
    echo 'Values' . $_POST['sellerID'] . '<br/>' . $_POST['item_id'] . '<br/>' . 
        $_POST['price'] . '<br/>' . $_POST['quantity'];
}
else
{
    echo 'Did not work sorry';
}

?>