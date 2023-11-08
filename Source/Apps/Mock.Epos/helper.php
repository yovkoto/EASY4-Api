<?php

function binaryToString($binary)
{
	return iconv(mb_detect_encoding($binary, mb_detect_order(), true), "UTF-8", $binary);

    $binaries = explode(' ', $binary);
 
    $string = null;

    foreach ($binary as $b) {
        $string .= pack('H*', dechex(bindec($b)));
    }
 
    return $string;    
}

function findTag($text, $tag) {
	$start = "<$tag>";
	$end   = "</$tag>";

	$i1 = strpos($text, $start);

	if($i1 === false) {
		return null;
	}

	$i2 = strpos($text, $end);

	return substr($text, $i1 + strlen($start), $i2 - $i1 - strlen($start));
}
